using Microsoft.EntityFrameworkCore;
using WorkflowService.Data;
using WorkflowService.Models.Entities.Workflow;
using WorkflowService.Repositories.Interfaces;

namespace WorkflowService.Repositories.Implementations
{
    /// <summary>
    /// EF Core implementation of IProductPricingInventoryRepository.
    /// </summary>
    public class ProductPricingInventoryRepository : IProductPricingInventoryRepository
    {
        #region Fields

        private readonly WorkflowDbContext _context;

        #endregion

        #region Constructor

        public ProductPricingInventoryRepository(WorkflowDbContext context)
        {
            _context = context;
        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public async Task<ProductPricingInventory?> GetByProductWorkflowIdAsync(int productWorkflowId)
        {
            return await _context.ProductPricingInventories
                .FirstOrDefaultAsync(p => p.ProductWorkflowId == productWorkflowId);
        }

        /// <inheritdoc/>
        public async Task<ProductPricingInventory> CreateAsync(ProductPricingInventory pricingInventory)
        {
            _context.ProductPricingInventories.Add(pricingInventory);
            await _context.SaveChangesAsync();
            return pricingInventory;
        }

        /// <inheritdoc/>
        public async Task<ProductPricingInventory> UpdateAsync(ProductPricingInventory pricingInventory)
        {
            _context.ProductPricingInventories.Update(pricingInventory);
            await _context.SaveChangesAsync();
            return pricingInventory;
        }

        #endregion
    }
}
