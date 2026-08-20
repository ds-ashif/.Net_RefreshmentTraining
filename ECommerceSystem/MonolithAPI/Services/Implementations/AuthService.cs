using MonolithAPI.Authentication;
using MonolithAPI.Helpers.Responses;
using MonolithAPI.Models.DTOs.Authentication;
using MonolithAPI.Models.Entities.Authentication;
using MonolithAPI.Repositories.Interfaces;
using MonolithAPI.Services.Interfaces;

namespace MonolithAPI.Services.Implementations
{
    /// <summary>
    /// Handles user registration and login.
    /// Coordinates between the user repository, password hasher, and JWT service.
    /// </summary>
    public class AuthService : IAuthService
    {
        #region Fields

        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;

        #endregion

        #region Constructor

        public AuthService(
            IUserRepository userRepository,
            PasswordHasher passwordHasher,
            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Creates a new user account.
        /// Returns a failure response (not an exception) if the email is already taken —
        /// so the controller can send a clean 400 without hitting the exception middleware.
        /// </summary>
        public async Task<ApiResponse<string>> RegisterAsync(RegisterRequestDto request)
        {
            if (await _userRepository.EmailExistsAsync(request.Email))
            {
                request.Email = request.Email.Trim().ToLowerInvariant();
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = "Email already exists",
                    Data = null
                };
            }

            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                RoleId = request.RoleId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            // Hash before saving — plain-text password never touches the database.
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return new ApiResponse<string>
            {
                Success = true,
                Message = "Registration Successful",
                Data = "User registered successfully"
            };
        }

        /// <summary>
        /// Validates credentials and issues a JWT on success.
        /// Inactive accounts are rejected even with correct credentials.
        /// </summary>
        public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request)
        {
            request.Email = request.Email.Trim().ToLowerInvariant();

            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
            {
                return new ApiResponse<LoginResponseDto>
                {
                    Success = false,
                    Message = "Invalid email or password",
                    Data = null
                };
            }

            if (!user.IsActive)
            {
                return new ApiResponse<LoginResponseDto>
                {
                    Success = false,
                    Message = "User account is inactive",
                    Data = null
                };
            }

            var passwordValid = _passwordHasher.VerifyPassword(
                user, user.PasswordHash, request.Password);

            if (!passwordValid)
            {
                return new ApiResponse<LoginResponseDto>
                {
                    Success = false,
                    Message = "Invalid email or password",
                    Data = null
                };
            }

            var tokenResult = _jwtService.GenerateToken(user);

            return new ApiResponse<LoginResponseDto>
            {
                Success = true,
                Message = "Login Successful",
                Data = new LoginResponseDto
                {
                    Token = tokenResult.Token,
                    Expiration = tokenResult.Expiration
                }
            };
        }

        #endregion
    }
}
