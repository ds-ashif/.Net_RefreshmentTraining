namespace WorkflowService.Models.Entities.Workflow
{
    /// <summary>
    /// Append-only audit log for all workflow actions.
    /// A new row is inserted for every action — rows are never updated or deleted.
    /// This gives a tamper-evident, chronological history of what happened to a product.
    /// </summary>
    public class WorkflowAudit
    {
        /// <summary>Primary key.</summary>
        public int Id { get; set; }

        /// <summary>Foreign key to ProductWorkflows.</summary>
        public int ProductWorkflowId { get; set; }

        /// <summary>
        /// What happened. Examples: "WorkflowCreated", "StatusChanged",
        /// "PricingUpdated", "InventoryUpdated", "SubmittedForReview".
        /// </summary>
        public string Action { get; set; } = string.Empty;

        /// <summary>Previous status — populated only on status change actions.</summary>
        public string? FromStatus { get; set; }

        /// <summary>New status — populated only on status change actions.</summary>
        public string? ToStatus { get; set; }

        /// <summary>
        /// Optional note. Required by business rules when a product is rejected.
        /// Also used for approval notes and auto-generated enrichment messages.
        /// </summary>
        public string? Remark { get; set; }

        /// <summary>Email of the user who performed the action, extracted from the JWT.</summary>
        public string PerformedBy { get; set; } = string.Empty;

        public DateTime PerformedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Navigation property back to the parent workflow record.</summary>
        public ProductWorkflow ProductWorkflow { get; set; } = null!;
    }
}
