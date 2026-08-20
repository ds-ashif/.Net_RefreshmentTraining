using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonolithAPI.Models.DTOs.Catalog;
using MonolithAPI.Services.Interfaces;

namespace MonolithAPI.Controllers
{
    /// <summary>
    /// Exposes CRUD endpoints for product categories.
    /// All endpoints require a valid JWT. Write operations are role-restricted.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        #region Fields

        private readonly ICategoryService _categoryService;

        #endregion

        #region Constructor

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        #endregion

        #region Endpoints

        /// <summary>GET /api/categories — returns all categories.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
        {
            var categories = await _categoryService.GetAllAsync();
            return Ok(categories);
        }

        /// <summary>GET /api/categories/{id} — returns a single category or 404.</summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetById(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
                return NotFound();
            return Ok(category);
        }

        /// <summary>
        /// POST /api/categories — creates a new category.
        /// Restricted to Admin and ProductManager.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,ProductManager")]
        public async Task<ActionResult<CategoryDto>> Create(CreateCategoryDto dto)
        {
            var category = await _categoryService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
        }

        /// <summary>
        /// PUT /api/categories/{id} — updates an existing category.
        /// Restricted to Admin and ProductManager.
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,ProductManager")]
        public async Task<ActionResult<CategoryDto>> Update(int id, UpdateCategoryDto dto)
        {
            var category = await _categoryService.UpdateAsync(id, dto);
            if (category == null)
                return NotFound();
            return Ok(category);
        }

        /// <summary>
        /// DELETE /api/categories/{id} — deletes a category.
        /// Restricted to Admin only. Will fail if products are linked to this category.
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _categoryService.DeleteAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }

        #endregion
    }
}
