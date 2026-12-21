using MediatR;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Auth.PasswordReset;

public class RequestPasswordResetCommandHandler(
    IUserRepository users,
    IPasswordResetEmailSender emailSender) : IRequestHandler<RequestPasswordResetCommand>
{
    public async Task Handle(RequestPasswordResetCommand request, CancellationToken ct)
    {
        if (!emailSender.IsConfigured) return;

        var user = await users.GetByEmailAsync(request.Email, ct);
        if (user is null) return;

        var token = PasswordResetToken.Generate();
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(PasswordResetToken.LifetimeMinutes);
        var cooldownCutoff = expiresAt.AddMinutes(-1);

        if (await users.TryIssuePasswordResetAsync(
            user.Id, user.Email, user.PasswordHash, PasswordResetToken.Hash(token), expiresAt, cooldownCutoff, ct))
        {
            await emailSender.SendAsync(user.Email, token, ct);
        }
    }
}
