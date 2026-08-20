using MonolithAPI.Models.DTOs.Reporting;

namespace MonolithAPI.Services.Interfaces
{
    /// <summary>
    /// Business logic contract for reporting.
    /// ReportingController depends on this — not on the concrete class.
    /// </summary>
    public interface IReportingService
    {
        /// <summary>
        /// Assembles catalog KPIs from ECommerceDB for the admin dashboard.
        /// </summary>
        Task<CatalogSummaryDto> GetCatalogSummaryAsync();
    }
}
