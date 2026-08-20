using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkflowService.Helpers.Constants;
using WorkflowService.Helpers.Responses;
using WorkflowService.Models.DTOs.Workflow;
using WorkflowService.Services.Interfaces;

namespace WorkflowService.Controllers
{
    /// <summary>
    /// Exposes the product workflow lifecycle endpoints.
    /// Every endpoint requires a valid JWT issued by MonolithAPI.
    /// Role restrictions mirror the PRD: sensitive actions (approve/publish) are Admin-only.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/workflow/products")]
    public class WorkflowController : ControllerBase
    {
        #region Fields

        private readonly IProductWorkflowService _workflowService;

        #endregion

        #region Constructor

        public WorkflowController(IProductWorkflowService workflowService)
        {
            _workflowService = workflowService;
        }

        #endregion

        #region Private Helpers

        /// <summary>
        /// Reads the caller's email from the validated JWT.
        /// Written into every audit row so we know who performed each action.
        /// </summary>
        private string GetCallerEmail() =>
            User.FindFirstValue(ClaimTypes.Email)
            ?? User.FindFirstValue("email")
            ?? User.Identity?.Name
            ?? "unknown";

        #endregion

        #region Endpoints

        /// <summary>
        /// POST /api/workflow/products
        /// Initialises a Draft workflow record for a product.
        /// Called automatically by MonolithAPI after product creation.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.ProductManager}")]
        public async Task<IActionResult> CreateWorkflow([FromBody] CreateWorkflowDto dto)
        {
            var result = await _workflowService.CreateWorkflowAsync(dto);

            return CreatedAtAction(
                nameof(GetWorkflowByProductId),
                new { productId = result.ProductId },
                new ApiResponse<WorkflowDto>
                {
                    Success = true,
                    Message = "Workflow record created. Status: Draft.",
                    Data    = result
                });
        }

        /// <summary>
        /// GET /api/workflow/products/{productId}
        /// Returns the full workflow record including pricing and audit history.
        /// </summary>
        [HttpGet("{productId:int}")]
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.ProductManager},{UserRoles.ContentExecutive}")]
        public async Task<IActionResult> GetWorkflowByProductId(int productId)
        {
            var result = await _workflowService.GetWorkflowByProductIdAsync(productId);

            return Ok(new ApiResponse<WorkflowDto>
            {
                Success = true,
                Message = "Workflow details retrieved successfully.",
                Data    = result
            });
        }

        /// <summary>
        /// PUT /api/workflow/products/{productId}/pricing
        /// Saves or updates pricing (MRP, SalePrice, Currency).
        /// Auto-advances status from Draft to InEnrichment on first save.
        /// </summary>
        [HttpPut("{productId:int}/pricing")]
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.ProductManager}")]
        public async Task<IActionResult> UpdatePricing(
            int productId, [FromBody] UpdatePricingDto dto)
        {
            var result = await _workflowService.UpdatePricingAsync(
                productId, dto, GetCallerEmail());

            return Ok(new ApiResponse<PricingInventoryDto>
            {
                Success = true,
                Message = "Pricing updated successfully.",
                Data    = result
            });
        }

        /// <summary>
        /// PUT /api/workflow/products/{productId}/inventory
        /// Saves or updates stock quantity. StockStatus is calculated automatically.
        /// ContentExecutive can also call this — inventory is an enrichment activity.
        /// </summary>
        [HttpPut("{productId:int}/inventory")]
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.ProductManager},{UserRoles.ContentExecutive}")]
        public async Task<IActionResult> UpdateInventory(
            int productId, [FromBody] UpdateInventoryDto dto)
        {
            var result = await _workflowService.UpdateInventoryAsync(
                productId, dto, GetCallerEmail());

            return Ok(new ApiResponse<PricingInventoryDto>
            {
                Success = true,
                Message = "Inventory updated successfully.",
                Data    = result
            });
        }

        /// <summary>
        /// POST /api/workflow/products/{productId}/submit
        /// ProductManager submits a product for review.
        /// Service validates: status = InEnrichment, pricing saved, stock > 0.
        /// </summary>
        [HttpPost("{productId:int}/submit")]
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.ProductManager}")]
        public async Task<IActionResult> SubmitForReview(
            int productId, [FromBody] SubmitForReviewDto dto)
        {
            var result = await _workflowService.SubmitForReviewAsync(
                productId, dto, GetCallerEmail());

            return Ok(new ApiResponse<WorkflowDto>
            {
                Success = true,
                Message = "Product submitted for review. Status: ReadyForReview.",
                Data    = result
            });
        }

        /// <summary>
        /// PUT /api/workflow/products/{productId}/status
        /// Admin-only. Approve, Reject, Publish, or Archive a product.
        /// Illegal transitions and missing rejection remarks return 400.
        /// </summary>
        [HttpPut("{productId:int}/status")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> UpdateStatus(
            int productId, [FromBody] UpdateWorkflowStatusDto dto)
        {
            var result = await _workflowService.UpdateStatusAsync(
                productId, dto, GetCallerEmail());

            return Ok(new ApiResponse<WorkflowDto>
            {
                Success = true,
                Message = $"Product status updated to '{dto.NewStatus}'.",
                Data    = result
            });
        }

        #endregion
    }
}
