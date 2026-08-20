using WorkflowService.Models.Entities.Workflow;

namespace WorkflowService.Repositories.Interfaces
{
    /// <summary>
    /// Data access contract for the WorkflowAudits table.
    /// Audit rows are append-only — no update or delete operations are defined here.
    /// </summary>
    public interface IWorkflowAuditRepository
    {
        /// <summary>Returns all audit rows for a workflow record, newest first.</summary>
        Task<List<WorkflowAudit>> GetByProductWorkflowIdAsync(int productWorkflowId);

        /// <summary>Inserts a new audit row. Never call Update or Delete on audit data.</summary>
        Task<WorkflowAudit> CreateAsync(WorkflowAudit audit);
    }
}
