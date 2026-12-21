using MediatR;

namespace RentalSoftware.Application.Auth.PasswordReset;

public record RequestPasswordResetCommand(string Email) : IRequest;
