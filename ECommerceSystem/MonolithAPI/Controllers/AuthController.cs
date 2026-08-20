using Microsoft.AspNetCore.Mvc;
using MonolithAPI.Models.DTOs.Authentication;
using MonolithAPI.Services.Interfaces;

namespace MonolithAPI.Controllers
{
    /// <summary>
    /// Handles user registration and login.
    /// No [Authorize] here — these endpoints must be accessible without a token.
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        #region Fields

        private readonly IAuthService _authService;

        #endregion

        #region Constructor

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        #endregion

        #region Endpoints

        /// <summary>
        /// POST /api/auth/register
        /// Creates a new internal user account.
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request)
        {
            var response = await _authService.RegisterAsync(request);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        /// <summary>
        /// POST /api/auth/login
        /// Validates credentials and returns a JWT token.
        /// Copy the token and use it in the Swagger Authorize dialog.
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var response = await _authService.LoginAsync(request);

            if (!response.Success)
                return Unauthorized(response);

            return Ok(response);
        }

        #endregion
    }
}
