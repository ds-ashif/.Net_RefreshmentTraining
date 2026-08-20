using FluentValidation;

namespace MonolithAPI.Models.DTOs.Catalog
{
    /// <summary>Validates category update requests.</summary>
    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}
