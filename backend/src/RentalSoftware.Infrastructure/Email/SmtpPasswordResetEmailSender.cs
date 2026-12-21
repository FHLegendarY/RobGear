using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using RentalSoftware.Application.Common.Interfaces;

namespace RentalSoftware.Infrastructure.Email;

public class SmtpPasswordResetEmailSender(IConfiguration configuration, ILogger<SmtpPasswordResetEmailSender> logger) : IPasswordResetEmailSender
{
    private readonly IConfigurationSection _settings = configuration.GetSection("PasswordReset");
    private readonly bool _development = configuration["ASPNETCORE_ENVIRONMENT"] == "Development";

    private bool UseLocalMailpit =>
        _development && string.Equals(_settings["SmtpHost"], "mailpit", StringComparison.OrdinalIgnoreCase);

    private string? FromAddress => UseLocalMailpit ? "no-reply@robgear.test" : _settings["From"];

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_settings["SmtpHost"]) &&
        MailboxAddress.TryParse(FromAddress, out _) &&
        (UseLocalMailpit || string.IsNullOrWhiteSpace(_settings["SmtpUser"]) ||
            !string.IsNullOrWhiteSpace(_settings["SmtpPassword"])) &&
        Uri.TryCreate(_settings["PublicBaseUrl"], UriKind.Absolute, out var url) &&
        (url.Scheme == Uri.UriSchemeHttps || (_development && url.Scheme == Uri.UriSchemeHttp && url.IsLoopback));

    public Task SendAsync(string email, string token, CancellationToken ct)
    {
        var baseUrl = new Uri(_settings["PublicBaseUrl"]!, UriKind.Absolute);
        var resetUrl = new Uri(baseUrl, $"/reset-password.html#token={token}");
        return SendMessageAsync(email, "Reset your RobGear password",
            $"Open this link to reset your RobGear password:\n\n{resetUrl.AbsoluteUri}\n\n" +
            "The link expires in 30 minutes and can be used once.\n" +
            "If you did not request a reset, you can ignore this message.", ct);
    }

    public Task SendRegistrationCodeAsync(string email, string code, CancellationToken ct) =>
        SendMessageAsync(email, "Код подтверждения RobGear",
            $"Код подтверждения RobGear: {code}\n\nКод действует 15 минут. " +
            "Если вы не регистрировались на RobGear, проигнорируйте это письмо.", ct);

    private async Task SendMessageAsync(string email, string subject, string body, CancellationToken ct)
    {
        var security = UseLocalMailpit
            ? SecureSocketOptions.None
            : _settings["SmtpSecurity"] == "SslOnConnect"
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;
        var defaultPort = security == SecureSocketOptions.SslOnConnect ? 465 : 587;
        var port = UseLocalMailpit
            ? 1025
            : int.TryParse(_settings["SmtpPort"], out var configuredPort) ? configuredPort : defaultPort;
        using var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(FromAddress!));
        message.To.Add(new MailboxAddress(string.Empty, email));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var smtp = new SmtpClient();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        await smtp.ConnectAsync(_settings["SmtpHost"]!, port, security, timeout.Token);
        if (!UseLocalMailpit && !string.IsNullOrWhiteSpace(_settings["SmtpUser"]))
        {
            await smtp.AuthenticateAsync(_settings["SmtpUser"]!, _settings["SmtpPassword"] ?? "", timeout.Token);
        }
        await smtp.SendAsync(new MailKit.SendRequest(message), timeout.Token);
        logger.LogInformation("RobGear email accepted by the SMTP server.");
        await smtp.DisconnectAsync(true, timeout.Token);
    }
}
