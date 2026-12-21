using FluentValidation;

namespace RentalSoftware.Application.Auth.ChangeEmail;

public class ChangeEmailValidator : AbstractValidator<ChangeEmailCommand>
{
    public ChangeEmailValidator()
    {
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("New email is required.")
            .MaximumLength(320)
            .EmailAddress().WithMessage("Enter a valid email address.");

        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required.");
    }
}
