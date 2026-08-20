using FluentValidation;

namespace WorkflowService.Models.DTOs.Workflow
{
    /// <summary>Validates inventory update requests.</summary>
    public class UpdateInventoryValidator : AbstractValidator<UpdateInventoryDto>
    {
        public UpdateInventoryValidator()
        {
            // Zero is valid — it means out of stock.
            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Stock quantity cannot be negative.");
        }
    }
}
