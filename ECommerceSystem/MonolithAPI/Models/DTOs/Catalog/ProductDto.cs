namespace MonolithAPI.Models.DTOs.Catalog
{
    /// <summary>
    /// Response shape for product data.
    /// CategoryName is included so clients don't need a separate category lookup.
    /// </summary>
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = null!;
        public string SKU { get; set; } = null!;
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
