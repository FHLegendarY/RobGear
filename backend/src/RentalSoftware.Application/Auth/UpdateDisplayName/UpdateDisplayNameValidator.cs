using FluentValidation;
using RentalSoftware.Domain.Entities;

namespace RentalSoftware.Application.Auth.UpdateDisplayName;

public class UpdateDisplayNameValidator : AbstractValidator<UpdateDisplayNameCommand>
{
    public UpdateDisplayNameValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty().WithMessage("Display name cannot be blank.")
            .MaximumLength(User.DisplayNameMaxLength);
    }
}
