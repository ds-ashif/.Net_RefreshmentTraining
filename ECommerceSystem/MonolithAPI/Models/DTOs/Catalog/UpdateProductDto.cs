namespace MonolithAPI.Models.DTOs.Catalog
{
    /// <summary>
    /// Payload for PUT /api/products/{id}.
    /// Includes IsActive so product managers can deactivate a product without deleting it.
    /// </summary>
    public class UpdateProductDto
    {
        public string Name { get; set; } = null!;
        public string SKU { get; set; } = null!;
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public bool IsActive { get; set; }
    }
}
