namespace MonolithAPI.Models.DTOs.Reporting
{
    /// <summary>Used inside CatalogSummaryDto to show product count per category.</summary>
    public class CategoryProductCountDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public int ProductCount { get; set; }
    }
}
