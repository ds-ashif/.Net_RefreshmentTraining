using FluentValidation;

namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>
    /// Validates pricing update requests.
    /// Enforces PRD test case TC08: SalePrice must not exceed MRP.
    /// </summary>
    public class UpdatePricingValidator : AbstractValidator<UpdatePricingDto>
    {
        public UpdatePricingValidator()
        {
            RuleFor(x => x.MRP)
                .GreaterThan(0).WithMessage("MRP must be greater than zero.");

            RuleFor(x => x.SalePrice)
                .GreaterThan(0).WithMessage("Sale price must be greater than zero.");

            // Cross-field rule — SalePrice is compared against the sibling MRP property.
            RuleFor(x => x.SalePrice)
                .LessThanOrEqualTo(x => x.MRP)
                .WithMessage("Sale price must not exceed MRP.");

            RuleFor(x => x.Currency)
                .NotEmpty().WithMessage("Currency is required.")
                .MaximumLength(10);
        }
    }
}
