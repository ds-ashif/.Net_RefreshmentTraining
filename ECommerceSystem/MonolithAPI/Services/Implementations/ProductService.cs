using MonolithAPI.Models.DTOs.Catalog;
using MonolithAPI.Models.Entities.Catalog;
using MonolithAPI.Repositories.Interfaces;
using MonolithAPI.Services.Interfaces;

namespace MonolithAPI.Services.Implementations
{
    /// <summary>
    /// Handles all business logic for product management.
    /// After a product is saved, notifies WorkflowService to create a Draft workflow record.
    /// </summary>
    public class ProductService : IProductService
    {
        #region Fields

        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWorkflowServiceClient _workflowClient;

        #endregion

        #region Constructor

        public ProductService(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IWorkflowServiceClient workflowClient)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _workflowClient = workflowClient;
        }

        #endregion

        #region Public Methods

        /// <summary>Returns all products with their category name.</summary>
        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(MapToDto);
        }

        /// <summary>Returns a single product, or null if not found.</summary>
        public async Task<ProductDto?> GetByIdAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            return product == null ? null : MapToDto(product);
        }

        /// <summary>
        /// Creates a new product.
        /// Validates that the category exists and the SKU is unique before saving.
        /// On success, calls WorkflowService to initialise a Draft workflow record.
        /// If WorkflowService is unreachable, the product is still saved — catalog
        /// and workflow are independent concerns.
        /// </summary>
        public async Task<ProductDto> CreateAsync(
            CreateProductDto dto, string createdBy, string bearerToken)
        {
            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
            if (category == null)
                throw new ArgumentException("Category not found.");

            var existingProduct = await _productRepository.GetBySkuAsync(dto.SKU);
            if (existingProduct != null)
                throw new InvalidOperationException("A product with this SKU already exists.");

            var product = new Product
            {
                Name = dto.Name,
                SKU = dto.SKU,
                Description = dto.Description,
                CategoryId = dto.CategoryId,
                IsActive = true
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            product.Category = category;

            // Fire-and-forget style — workflow failure doesn't roll back the product.
            await _workflowClient.InitialiseWorkflowAsync(
                productId: product.ProductId,
                createdBy: createdBy,
                bearerToken: bearerToken);

            return MapToDto(product);
        }

        /// <summary>
        /// Updates an existing product.
        /// Validates category existence and SKU uniqueness (allowing the same SKU on same product).
        /// </summary>
        public async Task<ProductDto?> UpdateAsync(int productId, UpdateProductDto dto)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                return null;

            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
            if (category == null)
                throw new ArgumentException("Category not found.");

            var existingProduct = await _productRepository.GetBySkuAsync(dto.SKU);
            if (existingProduct != null && existingProduct.ProductId != productId)
                throw new InvalidOperationException("A product with this SKU already exists.");

            product.Name = dto.Name;
            product.SKU = dto.SKU;
            product.Description = dto.Description;
            product.CategoryId = dto.CategoryId;
            product.IsActive = dto.IsActive;

            await _productRepository.UpdateAsync(product);
            await _productRepository.SaveChangesAsync();

            product.Category = category;

            return MapToDto(product);
        }

        /// <summary>Deletes a product. Returns false if not found.</summary>
        public async Task<bool> DeleteAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                return false;

            await _productRepository.DeleteAsync(product);
            await _productRepository.SaveChangesAsync();

            return true;
        }

        #endregion

        #region Private Helpers

        /// <summary>Maps a Product entity to a ProductDto for API responses.</summary>
        private static ProductDto MapToDto(Product product) => new()
        {
            ProductId = product.ProductId,
            Name = product.Name,
            SKU = product.SKU,
            Description = product.Description,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.Name,
            IsActive = product.IsActive
        };

        #endregion
    }
}
