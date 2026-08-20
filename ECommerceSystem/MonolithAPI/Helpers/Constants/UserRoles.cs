namespace MonolithAPI.Helpers.Constants
{
    /// <summary>
    /// Centralised role name constants.
    /// Used in [Authorize(Roles = ...)] attributes across all controllers.
    /// Keeping them here avoids magic strings scattered through the codebase.
    /// These values must match exactly what is seeded into the Roles table.
    /// </summary>
    public static class UserRoles
    {
        public const string Admin            = "Admin";
        public const string ProductManager   = "ProductManager";
        public const string ContentExecutive = "ContentExecutive";
    }
}
