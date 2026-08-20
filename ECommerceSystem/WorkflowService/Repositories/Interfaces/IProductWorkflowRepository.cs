using WorkflowService.Models.Entities.Workflow;

namespace WorkflowService.Repositories.Interfaces
{
    /// <summary>
    /// Data access contract for the ProductWorkflows table.
    /// The service layer depends on this interface — not on the concrete class.
    /// </summary>
    public interface IProductWorkflowRepository
    {
        /// <summary>Finds a workflow record by its internal WorkflowDB Id. Includes related data.</summary>
        Task<ProductWorkflow?> GetByIdAsync(int id);

        /// <summary>
        /// Finds a workflow record by the ProductId from MonolithAPI.
        /// Includes PricingInventory and AuditHistory (ordered newest first).
        /// </summary>
        Task<ProductWorkflow?> GetByProductIdAsync(int productId);

        /// <summary>Returns true if a workflow record already exists for this ProductId.</summary>
        Task<bool> ExistsByProductIdAsync(int productId);

        Task<ProductWorkflow> CreateAsync(ProductWorkflow workflow);
        Task<ProductWorkflow> UpdateAsync(ProductWorkflow workflow);
    }
}
