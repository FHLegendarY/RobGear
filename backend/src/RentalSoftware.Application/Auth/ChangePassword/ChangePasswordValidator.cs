using System.Text;
using FluentValidation;

namespace RentalSoftware.Application.Auth.ChangePassword;

public class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required.");

        RuleFor(x => x.NewPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(8).WithMessage("New password must be at least 8 characters.")
            .Must(password => Encoding.UTF8.GetByteCount(password) <= 72)
            .WithMessage("New password must be at most 72 bytes.")
            .NotEqual(x => x.CurrentPassword).WithMessage("Choose a different new password.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword).WithMessage("New passwords do not match.");
    }
}
