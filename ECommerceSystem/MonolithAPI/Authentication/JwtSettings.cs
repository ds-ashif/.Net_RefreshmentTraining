namespace MonolithAPI.Authentication
{
    /// <summary>
    /// Holds the JWT configuration values read from appsettings.json.
    /// Bound via IOptions&lt;JwtSettings&gt; and injected into JwtService.
    /// </summary>
    public class JwtSettings
    {
        /// <summary>The secret key used to sign and verify tokens.</summary>
        public string SecretKey { get; set; } = string.Empty;

        /// <summary>Identifies who issued the token (e.g. "ECommerceSystem").</summary>
        public string Issuer { get; set; } = string.Empty;

        /// <summary>Identifies who the token is intended for (e.g. "ECommerceUsers").</summary>
        public string Audience { get; set; } = string.Empty;

        /// <summary>How long the token stays valid after it is issued.</summary>
        public int ExpirationMinutes { get; set; }
    }
}
