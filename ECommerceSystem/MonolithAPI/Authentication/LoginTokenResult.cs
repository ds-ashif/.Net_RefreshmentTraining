namespace MonolithAPI.Authentication
{
    /// <summary>
    /// Returned by JwtService after a token is generated.
    /// Passed back to the controller and wrapped in LoginResponseDto.
    /// </summary>
    public class LoginTokenResult
    {
        /// <summary>The signed JWT string to send to the client.</summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>When the token stops being valid.</summary>
        public DateTime Expiration { get; set; }
    }
}
