using Microsoft.EntityFrameworkCore;
using MonolithAPI.Data;
using MonolithAPI.Models.DTOs.Reporting;
using MonolithAPI.Repositories.Interfaces;

namespace MonolithAPI.Repositories.Implementations
{
    /// <summary>
    /// EF Core implementation of IReportingRepository.
    /// All queries are read-only aggregations against existing tables in ECommerceDB.
    /// No new tables or entities are needed — reporting computes results on the fly.
    /// </summary>
    public class ReportingRepository : IReportingRepository
    {
        #region Fields

        private readonly ApplicationDbContext _context;

        #endregion

        #region Constructor

        public ReportingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        #endregion

        #region Product Counts

        /// <inheritdoc/>
        public async Task<int> GetTotalProductCountAsync() =>
            await _context.Products.CountAsync();

        /// <inheritdoc/>
        public async Task<int> GetActiveProductCountAsync() =>
            await _context.Products.CountAsync(p => p.IsActive);

        /// <inheritdoc/>
        public async Task<int> GetProductsMissingDescriptionCountAsync() =>
            await _context.Products.CountAsync(p => string.IsNullOrWhiteSpace(p.Description));

        /// <inheritdoc/>
        public async Task<int> GetProductsMissingBrandCountAsync() =>
            await _context.Products.CountAsync(p => string.IsNullOrWhiteSpace(p.Brand));

        #endregion

        #region Category Counts

        /// <inheritdoc/>
        public async Task<int> GetTotalCategoryCountAsync() =>
            await _context.Categories.CountAsync();

        /// <inheritdoc/>
        public async Task<int> GetActiveCategoryCountAsync() =>
            await _context.Categories.CountAsync(c => c.IsActive);

        /// <inheritdoc/>
        public async Task<List<CategoryProductCountDto>> GetProductCountPerCategoryAsync()
        {
            // GROUP BY in LINQ — translates directly to a SQL GROUP BY query.
            // Efficient: one round trip to the database, no in-memory counting.
            return await _context.Products
                .Include(p => p.Category)
                .GroupBy(p => p.Category.Name)
                .Select(g => new CategoryProductCountDto
                {
                    CategoryName = g.Key,
                    ProductCount = g.Count()
                })
                .OrderByDescending(x => x.ProductCount)
                .ToListAsync();
        }

        #endregion

        #region User Counts

        /// <inheritdoc/>
        public async Task<int> GetTotalUserCountAsync() =>
            await _context.Users.CountAsync();

        /// <inheritdoc/>
        public async Task<List<UserCountByRoleDto>> GetUserCountByRoleAsync()
        {
            return await _context.Users
                .Include(u => u.Role)
                .GroupBy(u => u.Role!.Name)
                .Select(g => new UserCountByRoleDto
                {
                    RoleName = g.Key,
                    UserCount = g.Count()
                })
                .OrderBy(x => x.RoleName)
                .ToListAsync();
        }

        #endregion
    }
}
