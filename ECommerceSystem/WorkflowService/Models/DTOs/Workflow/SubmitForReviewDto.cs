namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>
    /// Request DTO for POST /api/workflow/products/{productId}/submit.
    /// Sent by a ProductManager to move a product to ReadyForReview status.
    /// The service validates publish readiness before allowing the transition:
    ///   — pricing must be saved (MRP and SalePrice > 0)
    ///   — stock quantity must be > 0
    ///   — current status must be InEnrichment
    /// </summary>
    public class SubmitForReviewDto
    {
        /// <summary>Optional note from the Product Manager. Max 500 characters.</summary>
        public string? Note { get; set; }
    }
}
