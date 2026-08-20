using MonolithAPI.Helpers.Responses;
using MonolithAPI.Models.DTOs.Authentication;

namespace MonolithAPI.Services.Interfaces
{
    /// <summary>
    /// Contract for authentication operations.
    /// AuthController depends on this — not on the concrete AuthService class.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>Registers a new user. Returns a failure response if the email is taken.</summary>
        Task<ApiResponse<string>> RegisterAsync(RegisterRequestDto request);

        /// <summary>Validates credentials and returns a JWT on success.</summary>
        Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request);
    }
}
