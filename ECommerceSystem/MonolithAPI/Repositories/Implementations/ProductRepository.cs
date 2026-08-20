using Microsoft.EntityFrameworkCore;
using MonolithAPI.Data;
using MonolithAPI.Models.Entities.Catalog;
using MonolithAPI.Repositories.Interfaces;

namespace MonolithAPI.Repositories.Implementations
{
    /// <summary>
    /// EF Core implementation of IProductRepository.
    /// All database access for products goes through here.
    /// </summary>
    public class ProductRepository : IProductRepository
    {
        #region Fields

        private readonly ApplicationDbContext _context;

        #endregion

        #region Constructor

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            // Include Category so CategoryName is available without a second query.
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<Product?> GetByIdAsync(int productId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == productId);
        }

        /// <inheritdoc/>
        public async Task<Product?> GetBySkuAsync(string sku)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.SKU == sku);
        }

        /// <inheritdoc/>
        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        /// <inheritdoc/>
        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Product product)
        {
            _context.Products.Remove(product);
        }

        /// <inheritdoc/>
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        #endregion
    }
}
