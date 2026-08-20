namespace MonolithAPI.Models.DTOs.Catalog
{
    /// <summary>
    /// Payload for POST /api/categories.
    /// IsActive is not included — new categories always start as active.
    /// </summary>
    public class CreateCategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
