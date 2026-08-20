namespace MonolithAPI.Models.DTOs.Authentication
{
    /// <summary>
    /// Returned on successful login.
    /// The client stores this token and sends it as a Bearer header on every secured request.
    /// </summary>
    public class LoginResponseDto
    {
        /// <summary>The signed JWT string.</summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>When the token expires — client can use this to know when to re-login.</summary>
        public DateTime Expiration { get; set; }
    }
}
