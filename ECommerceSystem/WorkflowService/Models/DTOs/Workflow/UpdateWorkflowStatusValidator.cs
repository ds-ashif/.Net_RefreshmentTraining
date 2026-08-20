using FluentValidation;
using WorkflowService.Models.Entities.Workflow;

namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>
    /// Validates Admin status change requests.
    /// Only the four Admin-controlled statuses are accepted here.
    /// Submit for review uses a separate endpoint with different role rules.
    /// Remark is conditionally required — only when rejecting a product.
    /// </summary>
    public class UpdateWorkflowStatusValidator : AbstractValidator<UpdateWorkflowStatusDto>
    {
        private static readonly string[] AllowedStatuses =
        [
            WorkflowStatus.Approved.ToString(),
            WorkflowStatus.Rejected.ToString(),
            WorkflowStatus.Published.ToString(),
            WorkflowStatus.Archived.ToString()
        ];

        public UpdateWorkflowStatusValidator()
        {
            RuleFor(x => x.NewStatus)
                .NotEmpty().WithMessage("NewStatus is required.")
                .Must(s => AllowedStatuses.Contains(s))
                .WithMessage($"NewStatus must be one of: {string.Join(", ", AllowedStatuses)}.");

            // Remark is only mandatory on rejection — When() makes this conditional.
            RuleFor(x => x.Remark)
                .NotEmpty().WithMessage("A remark is required when rejecting a product.")
                .When(x => x.NewStatus == WorkflowStatus.Rejected.ToString());
        }
    }
}
