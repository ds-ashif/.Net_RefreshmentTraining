using FluentValidation;

namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>Validates submit-for-review requests. Note is optional — only length is checked.</summary>
    public class SubmitForReviewValidator : AbstractValidator<SubmitForReviewDto>
    {
        public SubmitForReviewValidator()
        {
            RuleFor(x => x.Note)
                .MaximumLength(500).WithMessage("Note must not exceed 500 characters.")
                .When(x => x.Note != null);
        }
    }
}
