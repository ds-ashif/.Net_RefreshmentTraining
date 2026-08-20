namespace MonolithAPI.Models.DTOs.Reporting
{
    /// <summary>
    /// Response DTO for GET /api/reports/summary.
    /// Contains catalog KPIs derived from ECommerceDB — products, categories, and users.
    /// Workflow status data (Draft, Published, etc.) lives in WorkflowDB and is not included here.
    /// </summary>
    public class CatalogSummaryDto
    {
        #region Product Stats

        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int InactiveProducts { get; set; }

        /// <summary>Products with no description — useful for content quality monitoring.</summary>
        public int ProductsMissingDescription { get; set; }

        /// <summary>Products with no brand — useful for catalog completeness checks.</summary>
        public int ProductsMissingBrand { get; set; }

        #endregion

        #region Category Stats

        public int TotalCategories { get; set; }
        public int ActiveCategories { get; set; }

        /// <summary>How many products sit in each category.</summary>
        public List<CategoryProductCountDto> ProductsPerCategory { get; set; } = new();

        #endregion

        #region User Stats

        public int TotalUsers { get; set; }

        /// <summary>How many users are in each role.</summary>
        public List<UserCountByRoleDto> UsersByRole { get; set; } = new();

        #endregion
    }
}
