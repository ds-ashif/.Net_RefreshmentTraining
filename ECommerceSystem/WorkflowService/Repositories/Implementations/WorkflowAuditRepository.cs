using Microsoft.EntityFrameworkCore;
using WorkflowService.Data;
using WorkflowService.Models.Entities.Workflow;
using WorkflowService.Repositories.Interfaces;

namespace WorkflowService.Repositories.Implementations
{
    /// <summary>
    /// EF Core implementation of IWorkflowAuditRepository.
    /// Only inserts are performed — audit data is never modified after creation.
    /// </summary>
    public class WorkflowAuditRepository : IWorkflowAuditRepository
    {
        #region Fields

        private readonly WorkflowDbContext _context;

        #endregion

        #region Constructor

        public WorkflowAuditRepository(WorkflowDbContext context)
        {
            _context = context;
        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public async Task<List<WorkflowAudit>> GetByProductWorkflowIdAsync(int productWorkflowId)
        {
            return await _context.WorkflowAudits
                .Where(a => a.ProductWorkflowId == productWorkflowId)
                .OrderByDescending(a => a.PerformedAt)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<WorkflowAudit> CreateAsync(WorkflowAudit audit)
        {
            _context.WorkflowAudits.Add(audit);
            await _context.SaveChangesAsync();
            return audit;
        }

        #endregion
    }
}
