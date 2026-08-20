namespace MonolithAPI.Models.Entities.Authentication
{
    /// <summary>
    /// Represents a user role (e.g. Admin, ProductManager, ContentExecutive).
    /// Roles are seeded at startup and drive all authorization decisions.
    /// </summary>
    public class Role
    {
        /// <summary>Primary key.</summary>
        public int Id { get; set; }

        /// <summary>Role name — must be unique. Used in [Authorize(Roles = "...")] attributes.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>All users assigned to this role.</summary>
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
