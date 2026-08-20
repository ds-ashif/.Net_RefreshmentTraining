namespace WorkflowService.Helpers.Constants
{
    /// <summary>
    /// Role name constants for WorkflowService authorization.
    /// These values are read from the JWT role claim issued by MonolithAPI.
    /// They must match exactly what MonolithAPI seeds into the Roles table.
    /// </summary>
    public static class UserRoles
    {
        public const string Admin            = "Admin";
        public const string ProductManager   = "ProductManager";
        public const string ContentExecutive = "ContentExecutive";
    }
}
