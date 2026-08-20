namespace MonolithAPI.Models.DTOs.Authentication
{
    /// <summary>
    /// Payload for POST /api/auth/register.
    /// Validated by RegisterRequestValidator before hitting the service.
    /// </summary>
    public class RegisterRequestDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; }  = string.Empty;

        /// <summary>Must be a valid unique email address.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>Plain-text password — hashed by PasswordHasher before storage.</summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>Must match a seeded Role ID from the Roles table.</summary>
        public int RoleId { get; set; }
    }
}
