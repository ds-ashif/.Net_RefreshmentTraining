using FluentValidation;

namespace MonolithAPI.Models.DTOs.Catalog
{
    /// <summary>Validates product creation requests.</summary>
    public class CreateProductValidator : AbstractValidator<CreateProductDto>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.SKU).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Description).MaximumLength(1000);
            RuleFor(x => x.CategoryId).GreaterThan(0);
        }
    }
}
