namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>
    /// Request DTO for POST /api/workflow/products.
    /// Sent by MonolithAPI immediately after a product is saved in ECommerceDB.
    /// WorkflowService creates a Draft workflow record using this data.
    /// </summary>
    public class CreateWorkflowDto
    {
        /// <summary>
        /// The ProductId from MonolithAPI's ECommerceDB.
        /// Stored as a plain integer — not a foreign key to any WorkflowDB table.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Email of the user who created the product.
        /// Extracted from the JWT by MonolithAPI and forwarded here for audit tracking.
        /// </summary>
        public string CreatedBy { get; set; } = string.Empty;
    }
}
