using MonolithAPI.Models.DTOs.Reporting;
using MonolithAPI.Repositories.Interfaces;
using MonolithAPI.Services.Interfaces;

namespace MonolithAPI.Services.Implementations
{
    /// <summary>
    /// Assembles the catalog summary report by calling each repository method
    /// and combining the results into a single response DTO.
    /// All queries run sequentially on the same scoped DbContext — safe and simple.
    /// </summary>
    public class ReportingService : IReportingService
    {
        #region Fields

        private readonly IReportingRepository _reportingRepository;

        #endregion

        #region Constructor

        public ReportingService(IReportingRepository reportingRepository)
        {
            _reportingRepository = reportingRepository;
        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public async Task<CatalogSummaryDto> GetCatalogSummaryAsync()
        {
            var totalProducts    = await _reportingRepository.GetTotalProductCountAsync();
            var activeProducts   = await _reportingRepository.GetActiveProductCountAsync();
            var missingDesc      = await _reportingRepository.GetProductsMissingDescriptionCountAsync();
            var missingBrand     = await _reportingRepository.GetProductsMissingBrandCountAsync();
            var totalCategories  = await _reportingRepository.GetTotalCategoryCountAsync();
            var activeCategories = await _reportingRepository.GetActiveCategoryCountAsync();
            var perCategory      = await _reportingRepository.GetProductCountPerCategoryAsync();
            var totalUsers       = await _reportingRepository.GetTotalUserCountAsync();
            var usersByRole      = await _reportingRepository.GetUserCountByRoleAsync();

            return new CatalogSummaryDto
            {
                TotalProducts              = totalProducts,
                ActiveProducts             = activeProducts,
                InactiveProducts           = totalProducts - activeProducts,
                ProductsMissingDescription = missingDesc,
                ProductsMissingBrand       = missingBrand,
                TotalCategories            = totalCategories,
                ActiveCategories           = activeCategories,
                ProductsPerCategory        = perCategory,
                TotalUsers                 = totalUsers,
                UsersByRole                = usersByRole
            };
        }

        #endregion
    }
}
