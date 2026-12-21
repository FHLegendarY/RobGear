using FluentValidation;
using System.Text;

namespace RentalSoftware.Application.Auth.PasswordReset;

public class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordValidator()
    {
        RuleFor(x => x.Token)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Matches("\\A[a-f0-9]{64}\\z").WithMessage("The reset link is invalid or expired.");

        RuleFor(x => x.NewPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(8).WithMessage("New password must be at least 8 characters.")
            .Must(password => Encoding.UTF8.GetByteCount(password) <= 72)
            .WithMessage("New password must be at most 72 bytes.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword).WithMessage("New passwords do not match.");
    }
}
