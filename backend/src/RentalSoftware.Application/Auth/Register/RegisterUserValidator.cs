using FluentValidation;
using RentalSoftware.Domain.Entities;

namespace RentalSoftware.Application.Auth.Register;

public class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is not valid.");

        RuleFor(x => x.DisplayName)
            .NotEmpty().WithMessage("Display name cannot be blank.")
            .MaximumLength(User.DisplayNameMaxLength).WithMessage($"Display name must be at most {User.DisplayNameMaxLength} characters.")
            .When(x => x.DisplayName is not null);

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.");
    }
}