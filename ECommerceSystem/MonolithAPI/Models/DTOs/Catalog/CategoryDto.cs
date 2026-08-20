namespace MonolithAPI.Models.DTOs.Catalog
{
    /// <summary>
    /// Response shape for category data. Returned by GET and POST/PUT endpoints.
    /// We return this instead of the raw entity to keep the API contract stable.
    /// </summary>
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
