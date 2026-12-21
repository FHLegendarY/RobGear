using MediatR;

namespace RentalSoftware.Application.Auth.PasswordReset;

public record ResetPasswordCommand(string Token, string NewPassword, string ConfirmPassword) : IRequest;
