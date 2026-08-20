using Microsoft.EntityFrameworkCore;
using WorkflowService.Data;
using WorkflowService.Models.Entities.Workflow;
using WorkflowService.Repositories.Interfaces;

namespace WorkflowService.Repositories.Implementations
{
    /// <summary>
    /// EF Core implementation of IProductWorkflowRepository.
    /// All database access for workflow records goes through here.
    /// </summary>
    public class ProductWorkflowRepository : IProductWorkflowRepository
    {
        #region Fields

        private readonly WorkflowDbContext _context;

        #endregion

        #region Constructor

        public ProductWorkflowRepository(WorkflowDbContext context)
        {
            _context = context;
        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public async Task<ProductWorkflow?> GetByIdAsync(int id)
        {
            return await _context.ProductWorkflows
                .Include(w => w.PricingInventory)
                .Include(w => w.AuditHistory.OrderByDescending(a => a.PerformedAt))
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        /// <inheritdoc/>
        public async Task<ProductWorkflow?> GetByProductIdAsync(int productId)
        {
            // Include loads related data in the same SQL query via JOINs.
            // Without Include, navigation properties would be null.
            return await _context.ProductWorkflows
                .Include(w => w.PricingInventory)
                .Include(w => w.AuditHistory.OrderByDescending(a => a.PerformedAt))
                .FirstOrDefaultAsync(w => w.ProductId == productId);
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsByProductIdAsync(int productId)
        {
            return await _context.ProductWorkflows
                .AnyAsync(w => w.ProductId == productId);
        }

        /// <inheritdoc/>
        public async Task<ProductWorkflow> CreateAsync(ProductWorkflow workflow)
        {
            _context.ProductWorkflows.Add(workflow);
            await _context.SaveChangesAsync();
            return workflow;
        }

        /// <inheritdoc/>
        public async Task<ProductWorkflow> UpdateAsync(ProductWorkflow workflow)
        {
            _context.ProductWorkflows.Update(workflow);
            await _context.SaveChangesAsync();
            return workflow;
        }

        #endregion
    }
}
