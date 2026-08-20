using MonolithAPI.Models.DTOs.Catalog;

namespace MonolithAPI.Services.Interfaces
{
    /// <summary>
    /// Business logic contract for category operations.
    /// CategoryController depends on this — not on the concrete class.
    /// </summary>
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(int categoryId);
        Task<CategoryDto> CreateAsync(CreateCategoryDto dto);
        Task<CategoryDto?> UpdateAsync(int categoryId, UpdateCategoryDto dto);
        Task<bool> DeleteAsync(int categoryId);
    }
}
