using MonolithAPI.Models.DTOs.Reporting;

namespace MonolithAPI.Repositories.Interfaces
{
    /// <summary>
    /// Read-only data access contract for reporting queries.
    /// No insert, update, or delete operations — reporting only reads existing data.
    /// </summary>
    public interface IReportingRepository
    {
        Task<int> GetTotalProductCountAsync();
        Task<int> GetActiveProductCountAsync();

        /// <summary>Products with a null or empty description — catalog quality indicator.</summary>
        Task<int> GetProductsMissingDescriptionCountAsync();

        /// <summary>Products with a null or empty brand — catalog quality indicator.</summary>
        Task<int> GetProductsMissingBrandCountAsync();

        Task<int> GetTotalCategoryCountAsync();
        Task<int> GetActiveCategoryCountAsync();

        /// <summary>Product count grouped by category name, ordered by count descending.</summary>
        Task<List<CategoryProductCountDto>> GetProductCountPerCategoryAsync();

        Task<int> GetTotalUserCountAsync();

        /// <summary>User count grouped by role name, ordered alphabetically.</summary>
        Task<List<UserCountByRoleDto>> GetUserCountByRoleAsync();
    }
}
