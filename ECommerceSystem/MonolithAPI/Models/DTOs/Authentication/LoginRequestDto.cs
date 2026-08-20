namespace MonolithAPI.Models.DTOs.Authentication
{
    /// <summary>
    /// Payload for POST /api/auth/login.
    /// </summary>
    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
