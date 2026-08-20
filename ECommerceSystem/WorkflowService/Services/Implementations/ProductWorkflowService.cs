using WorkflowService.Models.DTOs.Workflow;
using WorkflowService.Models.Entities.Workflow;
using WorkflowService.Repositories.Interfaces;
using WorkflowService.Services.Interfaces;

namespace WorkflowService.Services.Implementations
{
    /// <summary>
    /// Core business logic for the product workflow lifecycle.
    /// Enforces all status transition rules, publish readiness checks,
    /// and writes an audit row for every action taken.
    /// </summary>
    public class ProductWorkflowService : IProductWorkflowService
    {
        #region Fields

        private readonly IProductWorkflowRepository _workflowRepo;
        private readonly IProductPricingInventoryRepository _pricingRepo;
        private readonly IWorkflowAuditRepository _auditRepo;

        #endregion

        #region Constructor

        public ProductWorkflowService(
            IProductWorkflowRepository workflowRepo,
            IProductPricingInventoryRepository pricingRepo,
            IWorkflowAuditRepository auditRepo)
        {
            _workflowRepo = workflowRepo;
            _pricingRepo  = pricingRepo;
            _auditRepo    = auditRepo;
        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public async Task<WorkflowDto> CreateWorkflowAsync(CreateWorkflowDto dto)
        {
            if (await _workflowRepo.ExistsByProductIdAsync(dto.ProductId))
                throw new InvalidOperationException(
                    $"A workflow record already exists for product {dto.ProductId}.");

            var workflow = new ProductWorkflow
            {
                ProductId = dto.ProductId,
                Status    = WorkflowStatus.Draft.ToString(),
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var created = await _workflowRepo.CreateAsync(workflow);

            await WriteAuditAsync(created.Id, "WorkflowCreated",
                fromStatus: null, toStatus: WorkflowStatus.Draft.ToString(),
                remark: null, performedBy: dto.CreatedBy);

            return MapToWorkflowDto(created);
        }

        /// <inheritdoc/>
        public async Task<WorkflowDto> GetWorkflowByProductIdAsync(int productId)
        {
            var workflow = await _workflowRepo.GetByProductIdAsync(productId);
            if (workflow == null)
                throw new ArgumentException($"No workflow record found for product {productId}.");

            return MapToWorkflowDto(workflow);
        }

        /// <inheritdoc/>
        public async Task<PricingInventoryDto> UpdatePricingAsync(
            int productId, UpdatePricingDto dto, string performedBy)
        {
            var workflow = await GetWorkflowOrThrowAsync(productId);
            EnsureEditableStatus(workflow.Status, "update pricing for");

            var existing = await _pricingRepo.GetByProductWorkflowIdAsync(workflow.Id);
            ProductPricingInventory result;

            if (existing == null)
            {
                result = await _pricingRepo.CreateAsync(new ProductPricingInventory
                {
                    ProductWorkflowId = workflow.Id,
                    MRP           = dto.MRP,
                    SalePrice     = dto.SalePrice,
                    Currency      = dto.Currency,
                    StockQuantity = 0,
                    StockStatus   = "OutOfStock",
                    CreatedAt     = DateTime.UtcNow,
                    UpdatedAt     = DateTime.UtcNow
                });
            }
            else
            {
                existing.MRP       = dto.MRP;
                existing.SalePrice = dto.SalePrice;
                existing.Currency  = dto.Currency;
                existing.UpdatedAt = DateTime.UtcNow;
                result = await _pricingRepo.UpdateAsync(existing);
            }

            await MoveToEnrichmentIfDraftAsync(workflow, performedBy);

            await WriteAuditAsync(workflow.Id, "PricingUpdated",
                fromStatus: null, toStatus: null,
                remark: $"MRP: {dto.MRP}, SalePrice: {dto.SalePrice}, Currency: {dto.Currency}",
                performedBy: performedBy);

            return MapToPricingInventoryDto(result);
        }

        /// <inheritdoc/>
        public async Task<PricingInventoryDto> UpdateInventoryAsync(
            int productId, UpdateInventoryDto dto, string performedBy)
        {
            var workflow = await GetWorkflowOrThrowAsync(productId);
            EnsureEditableStatus(workflow.Status, "update inventory for");

            var existing = await _pricingRepo.GetByProductWorkflowIdAsync(workflow.Id);
            ProductPricingInventory result;

            if (existing == null)
            {
                // Create a skeleton record if pricing hasn't been saved yet.
                result = await _pricingRepo.CreateAsync(new ProductPricingInventory
                {
                    ProductWorkflowId = workflow.Id,
                    MRP           = 0,
                    SalePrice     = 0,
                    Currency      = "INR",
                    StockQuantity = dto.StockQuantity,
                    StockStatus   = ResolveStockStatus(dto.StockQuantity),
                    CreatedAt     = DateTime.UtcNow,
                    UpdatedAt     = DateTime.UtcNow
                });
            }
            else
            {
                existing.StockQuantity = dto.StockQuantity;
                existing.StockStatus   = ResolveStockStatus(dto.StockQuantity);
                existing.UpdatedAt     = DateTime.UtcNow;
                result = await _pricingRepo.UpdateAsync(existing);
            }

            await MoveToEnrichmentIfDraftAsync(workflow, performedBy);

            await WriteAuditAsync(workflow.Id, "InventoryUpdated",
                fromStatus: null, toStatus: null,
                remark: $"StockQuantity: {dto.StockQuantity}, StockStatus: {result.StockStatus}",
                performedBy: performedBy);

            return MapToPricingInventoryDto(result);
        }

        /// <inheritdoc/>
        public async Task<WorkflowDto> SubmitForReviewAsync(
            int productId, SubmitForReviewDto dto, string performedBy)
        {
            var workflow = await GetWorkflowOrThrowAsync(productId);

            if (workflow.Status != WorkflowStatus.InEnrichment.ToString())
                throw new ArgumentException(
                    $"Only products in '{WorkflowStatus.InEnrichment}' status can be submitted. " +
                    $"Current status: {workflow.Status}.");

            var pricing = await _pricingRepo.GetByProductWorkflowIdAsync(workflow.Id);

            if (pricing == null || pricing.MRP <= 0 || pricing.SalePrice <= 0)
                throw new ArgumentException("Pricing must be saved before submitting for review.");

            if (pricing.StockQuantity <= 0)
                throw new ArgumentException("Stock quantity must be greater than zero before submitting.");

            var fromStatus   = workflow.Status;
            workflow.Status  = WorkflowStatus.ReadyForReview.ToString();
            workflow.UpdatedAt = DateTime.UtcNow;

            await _workflowRepo.UpdateAsync(workflow);
            await WriteAuditAsync(workflow.Id, "SubmittedForReview",
                fromStatus: fromStatus, toStatus: WorkflowStatus.ReadyForReview.ToString(),
                remark: dto.Note, performedBy: performedBy);

            var updated = await _workflowRepo.GetByProductIdAsync(productId);
            return MapToWorkflowDto(updated!);
        }

        /// <inheritdoc/>
        public async Task<WorkflowDto> UpdateStatusAsync(
            int productId, UpdateWorkflowStatusDto dto, string performedBy)
        {
            var workflow = await GetWorkflowOrThrowAsync(productId);

            if (!Enum.TryParse<WorkflowStatus>(dto.NewStatus, out var newStatus))
                throw new ArgumentException($"Invalid status value: {dto.NewStatus}.");

            ValidateStatusTransition(workflow.Status, newStatus);

            var fromStatus   = workflow.Status;
            workflow.Status  = newStatus.ToString();
            workflow.UpdatedAt = DateTime.UtcNow;

            await _workflowRepo.UpdateAsync(workflow);
            await WriteAuditAsync(workflow.Id, "StatusChanged",
                fromStatus: fromStatus, toStatus: newStatus.ToString(),
                remark: dto.Remark, performedBy: performedBy);

            var updated = await _workflowRepo.GetByProductIdAsync(productId);
            return MapToWorkflowDto(updated!);
        }

        #endregion

        #region Private — Business Rules

        /// <summary>Loads a workflow record or throws 400 if it doesn't exist.</summary>
        private async Task<ProductWorkflow> GetWorkflowOrThrowAsync(int productId)
        {
            var workflow = await _workflowRepo.GetByProductIdAsync(productId);
            if (workflow == null)
                throw new ArgumentException($"No workflow record found for product {productId}.");
            return workflow;
        }

        /// <summary>
        /// Derives a human-readable stock label from the quantity.
        /// Threshold: 0 = OutOfStock, 1–10 = LowStock, >10 = InStock.
        /// </summary>
        private static string ResolveStockStatus(int quantity) => quantity switch
        {
            0    => "OutOfStock",
            <= 10 => "LowStock",
            _    => "InStock"
        };

        /// <summary>
        /// Automatically advances the status from Draft to InEnrichment
        /// the first time pricing or inventory data is saved.
        /// </summary>
        private async Task MoveToEnrichmentIfDraftAsync(
            ProductWorkflow workflow, string performedBy)
        {
            if (workflow.Status != WorkflowStatus.Draft.ToString())
                return;

            var fromStatus   = workflow.Status;
            workflow.Status  = WorkflowStatus.InEnrichment.ToString();
            workflow.UpdatedAt = DateTime.UtcNow;

            await _workflowRepo.UpdateAsync(workflow);
            await WriteAuditAsync(workflow.Id, "StatusChanged",
                fromStatus: fromStatus,
                toStatus: WorkflowStatus.InEnrichment.ToString(),
                remark: "Auto-advanced to InEnrichment on first enrichment save.",
                performedBy: performedBy);
        }

        /// <summary>
        /// Prevents pricing/inventory edits on products that are locked
        /// (Approved, Published, or Archived).
        /// </summary>
        private static void EnsureEditableStatus(string currentStatus, string action)
        {
            var lockedStatuses = new[]
            {
                WorkflowStatus.Approved.ToString(),
                WorkflowStatus.Published.ToString(),
                WorkflowStatus.Archived.ToString()
            };

            if (lockedStatuses.Contains(currentStatus))
                throw new ArgumentException(
                    $"Cannot {action} a product with status '{currentStatus}'. " +
                    "Only Draft, InEnrichment, or Rejected products can be edited.");
        }

        /// <summary>
        /// Enforces the legal status transitions defined in the PRD lifecycle.
        /// Any unlisted transition is rejected with a 400.
        /// </summary>
        private static void ValidateStatusTransition(
            string currentStatus, WorkflowStatus newStatus)
        {
            var allowed = new Dictionary<string, List<WorkflowStatus>>
            {
                [WorkflowStatus.ReadyForReview.ToString()] = [WorkflowStatus.Approved, WorkflowStatus.Rejected],
                [WorkflowStatus.Approved.ToString()]       = [WorkflowStatus.Published],
                [WorkflowStatus.Rejected.ToString()]       = [WorkflowStatus.Archived],
                [WorkflowStatus.Published.ToString()]      = [WorkflowStatus.Archived]
            };

            if (!allowed.TryGetValue(currentStatus, out var valid) || !valid.Contains(newStatus))
                throw new ArgumentException(
                    $"Cannot transition from '{currentStatus}' to '{newStatus}'. " +
                    "This transition is not allowed by the workflow lifecycle.");
        }

        #endregion

        #region Private — Audit

        /// <summary>Inserts a new audit row. Every workflow action calls this.</summary>
        private async Task WriteAuditAsync(
            int productWorkflowId, string action,
            string? fromStatus, string? toStatus,
            string? remark, string performedBy)
        {
            await _auditRepo.CreateAsync(new WorkflowAudit
            {
                ProductWorkflowId = productWorkflowId,
                Action      = action,
                FromStatus  = fromStatus,
                ToStatus    = toStatus,
                Remark      = remark,
                PerformedBy = performedBy,
                PerformedAt = DateTime.UtcNow
            });
        }

        #endregion

        #region Private — Mapping

        private static WorkflowDto MapToWorkflowDto(ProductWorkflow w) => new()
        {
            Id               = w.Id,
            ProductId        = w.ProductId,
            Status           = w.Status,
            CreatedBy        = w.CreatedBy,
            CreatedAt        = w.CreatedAt,
            UpdatedAt        = w.UpdatedAt,
            PricingInventory = w.PricingInventory != null
                ? MapToPricingInventoryDto(w.PricingInventory) : null,
            AuditHistory     = w.AuditHistory.Select(MapToAuditDto).ToList()
        };

        private static PricingInventoryDto MapToPricingInventoryDto(ProductPricingInventory p) => new()
        {
            Id            = p.Id,
            MRP           = p.MRP,
            SalePrice     = p.SalePrice,
            Currency      = p.Currency,
            StockQuantity = p.StockQuantity,
            StockStatus   = p.StockStatus,
            UpdatedAt     = p.UpdatedAt
        };

        private static WorkflowAuditDto MapToAuditDto(WorkflowAudit a) => new()
        {
            Id          = a.Id,
            Action      = a.Action,
            FromStatus  = a.FromStatus,
            ToStatus    = a.ToStatus,
            Remark      = a.Remark,
            PerformedBy = a.PerformedBy,
            PerformedAt = a.PerformedAt
        };

        #endregion
    }
}
