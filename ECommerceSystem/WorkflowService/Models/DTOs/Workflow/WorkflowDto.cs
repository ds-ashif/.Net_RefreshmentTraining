namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>
    /// Full workflow response returned by GET /api/workflow/products/{productId}.
    /// Includes pricing/inventory and full audit history so clients get everything in one call.
    /// </summary>
    public class WorkflowDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        /// <summary>Null until the first pricing or inventory save.</summary>
        public PricingInventoryDto? PricingInventory { get; set; }

        /// <summary>Ordered newest first. Empty until the first action is taken.</summary>
        public List<WorkflowAuditDto> AuditHistory { get; set; } = new();
    }
}
