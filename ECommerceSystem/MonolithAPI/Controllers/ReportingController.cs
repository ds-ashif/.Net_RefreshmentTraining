using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonolithAPI.Helpers.Constants;
using MonolithAPI.Helpers.Responses;
using MonolithAPI.Models.DTOs.Reporting;
using MonolithAPI.Services.Interfaces;

namespace MonolithAPI.Controllers
{
    /// <summary>
    /// Exposes reporting endpoints for the admin dashboard.
    /// All endpoints are restricted to the Admin role — no other role can access reports.
    /// </summary>
    [ApiController]
    [Route("api/reports")]
    [Authorize(Roles = UserRoles.Admin)]
    public class ReportingController : ControllerBase
    {
        #region Fields

        private readonly IReportingService _reportingService;

        #endregion

        #region Constructor

        public ReportingController(IReportingService reportingService)
        {
            _reportingService = reportingService;
        }

        #endregion

        #region Endpoints

        /// <summary>
        /// GET /api/reports/summary
        /// Returns catalog KPIs: product counts, category breakdown, and user counts by role.
        /// Data sourced from ECommerceDB only.
        /// </summary>
        [HttpGet("summary")]
        public async Task<IActionResult> GetCatalogSummary()
        {
            var result = await _reportingService.GetCatalogSummaryAsync();

            return Ok(new ApiResponse<CatalogSummaryDto>
            {
                Success = true,
                Message = "Catalog summary retrieved successfully.",
                Data = result
            });
        }

        #endregion
    }
}
