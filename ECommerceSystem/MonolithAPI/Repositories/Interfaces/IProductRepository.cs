using MonolithAPI.Models.Entities.Catalog;

namespace MonolithAPI.Repositories.Interfaces
{
    /// <summary>
    /// Data access contract for the Products table.
    /// ProductService depends on this — not on the concrete class.
    /// </summary>
    public interface IProductRepository
    {
        /// <summary>Returns all products with their category included.</summary>
        Task<IEnumerable<Product>> GetAllAsync();

        /// <summary>Finds a product by primary key and includes its category.</summary>
        Task<Product?> GetByIdAsync(int productId);

        /// <summary>Finds a product by SKU. Used for duplicate SKU validation.</summary>
        Task<Product?> GetBySkuAsync(string sku);

        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
        Task SaveChangesAsync();
    }
}
