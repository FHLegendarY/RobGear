using System.Threading.Channels;
using MediatR;
using RentalSoftware.Application.Auth.PasswordReset;
using RentalSoftware.Application.Common.Interfaces;

namespace RentalSoftware.Api.Common;

public class PasswordResetQueue(
    IServiceScopeFactory scopeFactory,
    IPasswordResetEmailSender emailSender,
    ILogger<PasswordResetQueue> logger)
    : BackgroundService
{
    private readonly Channel<string> _requests = Channel.CreateBounded<string>(
        new BoundedChannelOptions(100) { SingleReader = true, FullMode = BoundedChannelFullMode.DropWrite });

    public bool IsConfigured => emailSender.IsConfigured;

    public void Enqueue(string email) => _requests.Writer.TryWrite(email);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var email in _requests.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.Send(new RequestPasswordResetCommand(email), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                logger.LogWarning("Password reset email could not be processed ({ErrorType}).",
                    exception.GetType().Name);
            }
        }
    }
}
