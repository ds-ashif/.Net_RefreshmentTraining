using WorkflowService.Models.DTOs.Workflow;

namespace WorkflowService.Services.Interfaces
{
    /// <summary>
    /// Business logic contract for all workflow operations.
    /// WorkflowController depends on this — not on the concrete class.
    /// </summary>
    public interface IProductWorkflowService
    {
        /// <summary>Creates a Draft workflow record. Called by MonolithAPI after product creation.</summary>
        Task<WorkflowDto> CreateWorkflowAsync(CreateWorkflowDto dto);

        /// <summary>Returns the full workflow record including pricing and audit history.</summary>
        Task<WorkflowDto> GetWorkflowByProductIdAsync(int productId);

        /// <summary>Saves or updates pricing. Auto-advances status from Draft to InEnrichment.</summary>
        Task<PricingInventoryDto> UpdatePricingAsync(int productId, UpdatePricingDto dto, string performedBy);

        /// <summary>Saves or updates stock data. Auto-advances status from Draft to InEnrichment.</summary>
        Task<PricingInventoryDto> UpdateInventoryAsync(int productId, UpdateInventoryDto dto, string performedBy);

        /// <summary>
        /// Submits a product for review. Validates that pricing is saved and stock is > 0
        /// before allowing the transition to ReadyForReview.
        /// </summary>
        Task<WorkflowDto> SubmitForReviewAsync(int productId, SubmitForReviewDto dto, string performedBy);

        /// <summary>Admin-only. Approves, rejects, publishes, or archives a product.</summary>
        Task<WorkflowDto> UpdateStatusAsync(int productId, UpdateWorkflowStatusDto dto, string performedBy);
    }
}
