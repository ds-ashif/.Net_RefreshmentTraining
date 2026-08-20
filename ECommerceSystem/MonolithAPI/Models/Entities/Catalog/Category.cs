namespace MonolithAPI.Models.Entities.Catalog
{
    /// <summary>
    /// Represents a product category (e.g. Electronics, Clothing).
    /// Every product must belong to one category.
    /// Maps to the Categories table in ECommerceDB.
    /// </summary>
    public class Category
    {
        /// <summary>Primary key.</summary>
        public int CategoryId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        /// <summary>Inactive categories are hidden from users but kept for data integrity.</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>All products belonging to this category.</summary>
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
