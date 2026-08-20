using WorkflowService.Models.Entities.Workflow;

namespace WorkflowService.Repositories.Interfaces
{
    /// <summary>
    /// Data access contract for the ProductPricingInventories table.
    /// </summary>
    public interface IProductPricingInventoryRepository
    {
        /// <summary>Finds the pricing/inventory record for a given workflow ID.</summary>
        Task<ProductPricingInventory?> GetByProductWorkflowIdAsync(int productWorkflowId);

        Task<ProductPricingInventory> CreateAsync(ProductPricingInventory pricingInventory);
        Task<ProductPricingInventory> UpdateAsync(ProductPricingInventory pricingInventory);
    }
}
