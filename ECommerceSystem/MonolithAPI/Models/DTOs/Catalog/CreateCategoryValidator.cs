using FluentValidation;

namespace MonolithAPI.Models.DTOs.Catalog
{
    /// <summary>
    /// Validates category creation requests.
    /// Runs automatically before the controller method executes.
    /// </summary>
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}
