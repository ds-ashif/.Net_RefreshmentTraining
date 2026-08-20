namespace WorkflowService.Authentication
{
    /// <summary>
    /// Holds JWT configuration values read from appsettings.json.
    /// WorkflowService does NOT issue tokens — it only validates them.
    /// The values here must match MonolithAPI's JwtSettings exactly
    /// so tokens issued by MonolithAPI are accepted here.
    /// </summary>
    public class JwtSettings
    {
        /// <summary>The shared secret used to verify the token signature.</summary>
        public string SecretKey { get; set; } = string.Empty;

        /// <summary>Expected token issuer — must match MonolithAPI's value.</summary>
        public string Issuer { get; set; } = string.Empty;

        /// <summary>Expected token audience — must match MonolithAPI's value.</summary>
        public string Audience { get; set; } = string.Empty;

        public int ExpirationMinutes { get; set; }
    }
}
