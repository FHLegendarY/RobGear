using MediatR;

namespace RentalSoftware.Application.Auth.DeleteAccount;

public record DeleteAccountCommand(Guid UserId, string CurrentPassword) : IRequest;
