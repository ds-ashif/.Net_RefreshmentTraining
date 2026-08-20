namespace MonolithAPI.Models.DTOs.Catalog
{
    /// <summary>
    /// Payload for POST /api/products.
    /// IsActive is not included — new products always start as active.
    /// After creation, MonolithAPI notifies WorkflowService to initialise a Draft workflow record.
    /// </summary>
    public class CreateProductDto
    {
        public string Name { get; set; } = null!;

        /// <summary>Must be unique. Duplicate SKUs are rejected with 409 Conflict.</summary>
        public string SKU { get; set; } = null!;

        public string? Description { get; set; }

        /// <summary>Must reference an existing Category ID.</summary>
        public int CategoryId { get; set; }
    }
}
