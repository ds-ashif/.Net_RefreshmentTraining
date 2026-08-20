namespace MonolithAPI.Models.Entities.Authentication
{
    /// <summary>
    /// Represents an internal product operations user.
    /// Maps to the Users table in ECommerceDB.
    /// </summary>
    public class User
    {
        /// <summary>Primary key.</summary>
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        /// <summary>Unique email — used as the login identifier.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>Stored as a bcrypt hash. Plain-text password is never persisted.</summary>
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        /// <summary>Inactive users cannot log in even with valid credentials.</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Foreign key to the Roles table.</summary>
        public int RoleId { get; set; }

        /// <summary>Navigation property — loaded via Include() when needed.</summary>
        public Role? Role { get; set; }
    }
}
