namespace MonolithAPI.Models.DTOs.Catalog
{
    /// <summary>
    /// Payload for PUT /api/categories/{id}.
    /// Includes IsActive so admins can deactivate a category.
    /// </summary>
    public class UpdateCategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
