using FluentValidation;
using FluentValidation.Results;
using MediatR;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Auth.ChangePassword;

public class ChangePasswordCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher) : IRequestHandler<ChangePasswordCommand>
{
    public async Task Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException("User not found.");

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new ValidationException(
                [new ValidationFailure(nameof(request.CurrentPassword), "Current password is incorrect.")]);
        }

        var newHash = passwordHasher.Hash(request.NewPassword);
        if (!await users.TryUpdatePasswordHashAsync(user.Id, user.PasswordHash, newHash, ct))
        {
            throw new ConflictException("The password changed while saving. Please try again with your current password.");
        }
    }
}
