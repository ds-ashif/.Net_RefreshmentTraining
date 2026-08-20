namespace MonolithAPI.Models.DTOs.Reporting
{
    /// <summary>Used inside CatalogSummaryDto to show user count per role.</summary>
    public class UserCountByRoleDto
    {
        public string RoleName { get; set; } = string.Empty;
        public int UserCount { get; set; }
    }
}
