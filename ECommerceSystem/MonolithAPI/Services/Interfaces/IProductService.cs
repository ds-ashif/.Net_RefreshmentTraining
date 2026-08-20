using MonolithAPI.Models.DTOs.Catalog;

namespace MonolithAPI.Services.Interfaces
{
    /// <summary>
    /// Business logic contract for product operations.
    /// ProductController depends on this — not on the concrete class.
    /// </summary>
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(int productId);

        /// <summary>
        /// Creates a product and notifies WorkflowService to initialise a Draft workflow record.
        /// createdBy and bearerToken are extracted from the JWT by the controller.
        /// </summary>
        Task<ProductDto> CreateAsync(CreateProductDto dto, string createdBy, string bearerToken);

        Task<ProductDto?> UpdateAsync(int productId, UpdateProductDto dto);
        Task<bool> DeleteAsync(int productId);
    }
}
