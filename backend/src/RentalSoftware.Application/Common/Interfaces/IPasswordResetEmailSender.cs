namespace RentalSoftware.Application.Common.Interfaces;

public interface IPasswordResetEmailSender
{
    bool IsConfigured { get; }
    Task SendAsync(string email, string token, CancellationToken ct);
    Task SendRegistrationCodeAsync(string email, string code, CancellationToken ct);
}
