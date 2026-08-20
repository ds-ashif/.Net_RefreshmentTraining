using MonolithAPI.Models.DTOs.Catalog;
using MonolithAPI.Models.Entities.Catalog;
using MonolithAPI.Repositories.Interfaces;
using MonolithAPI.Services.Interfaces;

namespace MonolithAPI.Services.Implementations
{
    /// <summary>
    /// Handles all business logic for category management.
    /// Keeps controllers thin — no EF Core or database code here.
    /// </summary>
    public class CategoryService : ICategoryService
    {
        #region Fields

        private readonly ICategoryRepository _categoryRepository;

        #endregion

        #region Constructor

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        #endregion

        #region Public Methods

        /// <summary>Returns all categories mapped to DTOs.</summary>
        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.Select(MapToDto);
        }

        /// <summary>Returns a single category, or null if not found.</summary>
        public async Task<CategoryDto?> GetByIdAsync(int categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            return category == null ? null : MapToDto(category);
        }

        /// <summary>Creates a new category. New categories are always active.</summary>
        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = true
            };

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return MapToDto(category);
        }

        /// <summary>
        /// Updates an existing category. Returns null if the category doesn't exist.
        /// </summary>
        public async Task<CategoryDto?> UpdateAsync(int categoryId, UpdateCategoryDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category == null)
                return null;

            category.Name = dto.Name;
            category.Description = dto.Description;
            category.IsActive = dto.IsActive;

            await _categoryRepository.UpdateAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return MapToDto(category);
        }

        /// <summary>
        /// Deletes a category. Returns false if not found.
        /// Note: deletion is blocked by the database if products reference this category.
        /// </summary>
        public async Task<bool> DeleteAsync(int categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category == null)
                return false;

            await _categoryRepository.DeleteAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return true;
        }

        #endregion

        #region Private Helpers

        /// <summary>Maps a Category entity to a CategoryDto for API responses.</summary>
        private static CategoryDto MapToDto(Category category) => new()
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive
        };

        #endregion
    }
}
