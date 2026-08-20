namespace MonolithAPI.Models.Entities.Catalog
{
    /// <summary>
    /// Core catalog entity. Represents a product in the ecommerce system.
    /// Owned entirely by MonolithAPI — WorkflowService stores only the ProductId as a reference.
    /// Maps to the Products table in ECommerceDB.
    /// </summary>
    public class Product
    {
        /// <summary>Primary key.</summary>
        public int ProductId { get; set; }

        public string Name { get; set; } = string.Empty;

        /// <summary>Stock Keeping Unit — must be unique across all products.</summary>
        public string SKU { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? Brand { get; set; }

        /// <summary>Foreign key to the Categories table.</summary>
        public int CategoryId { get; set; }

        /// <summary>Inactive products are not shown to customers.</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Navigation property — loaded via Include() when needed.</summary>
        public Category Category { get; set; } = null!;
    }
}
