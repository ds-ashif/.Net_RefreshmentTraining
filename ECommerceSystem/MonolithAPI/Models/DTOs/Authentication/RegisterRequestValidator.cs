using FluentValidation;

namespace MonolithAPI.Models.DTOs.Authentication
{
    /// <summary>
    /// Validates the registration request before it reaches the service layer.
    /// FluentValidation runs this automatically — the controller never executes if validation fails.
    /// </summary>
    public class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);

            // Minimum 6 characters — keeps it simple for a training project.
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);

            RuleFor(x => x.RoleId).GreaterThan(0);
        }
    }
}
