namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>
    /// Response DTO for a single audit history entry.
    /// Used inside WorkflowDto.AuditHistory to show the full action trail.
    /// </summary>
    public class WorkflowAuditDto
    {
        public int Id { get; set; }
        public string Action { get; set; } = string.Empty;

        /// <summary>Null if the action was not a status change (e.g. PricingUpdated).</summary>
        public string? FromStatus { get; set; }

        /// <summary>Null if the action was not a status change.</summary>
        public string? ToStatus { get; set; }

        /// <summary>Rejection reason or approval note. Null if not provided.</summary>
        public string? Remark { get; set; }

        public string PerformedBy { get; set; } = string.Empty;
        public DateTime PerformedAt { get; set; }
    }
}
