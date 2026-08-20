using FluentValidation;

namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>Validates workflow creation requests from MonolithAPI.</summary>
    public class CreateWorkflowValidator : AbstractValidator<CreateWorkflowDto>
    {
        public CreateWorkflowValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0)
                .WithMessage("ProductId must be a positive integer.");

            RuleFor(x => x.CreatedBy)
                .NotEmpty().WithMessage("CreatedBy is required.")
                .MaximumLength(256);
        }
    }
}
