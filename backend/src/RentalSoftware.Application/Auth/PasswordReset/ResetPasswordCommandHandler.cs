using FluentValidation;
using FluentValidation.Results;
using MediatR;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Auth.PasswordReset;

public class ResetPasswordCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher) : IRequestHandler<ResetPasswordCommand>
{
    public async Task Handle(ResetPasswordCommand request, CancellationToken ct)
    {
        var hash = PasswordResetToken.Hash(request.Token);
        if (await users.HasActivePasswordResetAsync(hash, DateTime.UtcNow, ct))
        {
            var newPasswordHash = passwordHasher.Hash(request.NewPassword);
            if (await users.TryResetPasswordAsync(hash, newPasswordHash, Guid.NewGuid(), DateTime.UtcNow, ct))
            {
                return;
            }
        }

        throw new ValidationException(
            [new ValidationFailure(nameof(request.Token), "The reset link is invalid or expired.")]);
    }
}
