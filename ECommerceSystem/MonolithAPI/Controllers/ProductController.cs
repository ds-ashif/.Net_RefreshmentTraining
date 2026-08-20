using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonolithAPI.Models.DTOs.Catalog;
using MonolithAPI.Services.Interfaces;

namespace MonolithAPI.Controllers
{
    /// <summary>
    /// Exposes CRUD endpoints for products.
    /// On creation, the caller's JWT is forwarded to WorkflowService
    /// so a Draft workflow record is automatically initialised.
    /// </summary>
    [ApiController]
    [Route("api/products")]
    [Authorize]
    public class ProductController : ControllerBase
    {
        #region Fields

        private readonly IProductService _productService;

        #endregion

        #region Constructor

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        #endregion

        #region Private Helpers

        /// <summary>
        /// Reads the caller's email from the validated JWT claims.
        /// Passed to WorkflowService as the "createdBy" value for audit tracking.
        /// </summary>
        private string GetCallerEmail() =>
            User.FindFirstValue(ClaimTypes.Email)
            ?? User.FindFirstValue("email")
            ?? User.Identity?.Name
            ?? "unknown";

        /// <summary>
        /// Extracts the raw token string from the Authorization header.
        /// Forwarded to WorkflowService so it can validate the same JWT.
        /// </summary>
        private string GetBearerToken()
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            return authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                ? authHeader["Bearer ".Length..].Trim()
                : string.Empty;
        }

        #endregion

        #region Endpoints

        /// <summary>GET /api/products — returns all products with category names.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }

        /// <summary>GET /api/products/{id} — returns a single product or 404.</summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        /// <summary>
        /// POST /api/products — creates a product and triggers a WorkflowService call.
        /// Restricted to Admin and ProductManager.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,ProductManager")]
        public async Task<ActionResult<ProductDto>> Create(CreateProductDto dto)
        {
            var product = await _productService.CreateAsync(
                dto,
                createdBy: GetCallerEmail(),
                bearerToken: GetBearerToken());

            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
        }

        /// <summary>
        /// PUT /api/products/{id} — updates a product.
        /// Restricted to Admin, ProductManager, and ContentExecutive.
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,ProductManager,ContentExecutive")]
        public async Task<ActionResult<ProductDto>> Update(int id, UpdateProductDto dto)
        {
            var product = await _productService.UpdateAsync(id, dto);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        /// <summary>
        /// DELETE /api/products/{id} — deletes a product.
        /// Restricted to Admin only.
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productService.DeleteAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }

        #endregion
    }
}
