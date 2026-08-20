namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>
    /// Request DTO for PUT /api/workflow/products/{productId}/status.
    /// Admin-only. Used to Approve, Reject, Publish, or Archive a product.
    ///
    /// Valid values for NewStatus: Approved, Rejected, Published, Archived.
    /// Legal transitions are enforced in the service layer — invalid jumps return 400.
    /// Remark is required when NewStatus = "Rejected".
    /// </summary>
    public class UpdateWorkflowStatusDto
    {
        public string NewStatus { get; set; } = string.Empty;

        /// <summary>Required on rejection. Optional for other status changes.</summary>
        public string? Remark { get; set; }
    }
}
