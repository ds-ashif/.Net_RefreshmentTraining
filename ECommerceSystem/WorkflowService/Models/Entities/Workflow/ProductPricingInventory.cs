namespace WorkflowService.Models.Entities.Workflow
{
    /// <summary>
    /// Stores pricing and stock data for a product — one row per product.
    /// Has a 1-to-1 relationship with ProductWorkflow (same ProductWorkflowId).
    ///
    /// Design choice: the PRD defines separate API endpoints for pricing (/pricing)
    /// and inventory (/inventory), but both are stored in this single table.
    /// Keeping them together reduces entity count without limiting API flexibility.
    /// </summary>
    public class ProductPricingInventory
    {
        /// <summary>Primary key.</summary>
        public int Id { get; set; }

        /// <summary>Foreign key to ProductWorkflows — both tables live in WorkflowDB.</summary>
        public int ProductWorkflowId { get; set; }

        #region Pricing

        /// <summary>Maximum Retail Price — the listed original price.</summary>
        public decimal MRP { get; set; }

        /// <summary>Discounted sale price shown to customers. Must not exceed MRP.</summary>
        public decimal SalePrice { get; set; }

        /// <summary>ISO currency code, e.g. "INR" or "USD".</summary>
        public string Currency { get; set; } = "INR";

        #endregion

        #region Inventory

        public int StockQuantity { get; set; }

        /// <summary>
        /// Derived stock label: "InStock", "LowStock" (≤10), or "OutOfStock" (0).
        /// Calculated by the service and stored for quick display.
        /// </summary>
        public string StockStatus { get; set; } = "OutOfStock";

        #endregion

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Navigation property back to the parent workflow record.</summary>
        public ProductWorkflow ProductWorkflow { get; set; } = null!;
    }
}
