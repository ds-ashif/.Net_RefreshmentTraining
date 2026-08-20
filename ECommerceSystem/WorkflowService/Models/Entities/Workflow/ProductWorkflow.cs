namespace WorkflowService.Models.Entities.Workflow
{
    /// <summary>
    /// Core workflow record — one row per product.
    /// Tracks the current lifecycle status of a product from Draft through to Published or Archived.
    ///
    /// ProductId is a plain integer reference to MonolithAPI's Product entity.
    /// It is NOT a foreign key — there is no Product table in WorkflowDB.
    /// Cross-service data is exchanged via HTTP, never via shared tables.
    /// </summary>
    public class ProductWorkflow
    {
        /// <summary>Primary key.</summary>
        public int Id { get; set; }

        /// <summary>
        /// Reference to the product in MonolithAPI's ECommerceDB.
        /// Has a unique index to ensure one workflow record per product.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Current lifecycle status stored as a string (e.g. "Draft", "Published").
        /// Use WorkflowStatus enum in code for type safety.
        /// </summary>
        public string Status { get; set; } = WorkflowStatus.Draft.ToString();

        /// <summary>Email of the user who created this workflow record.</summary>
        public string CreatedBy { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Pricing and stock data for this product. Null until first enrichment save.</summary>
        public ProductPricingInventory? PricingInventory { get; set; }

        /// <summary>Full history of all workflow actions taken on this product.</summary>
        public ICollection<WorkflowAudit> AuditHistory { get; set; } = new List<WorkflowAudit>();
    }
}
