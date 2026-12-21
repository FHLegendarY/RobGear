using FluentValidation;
using FluentValidation.Results;
using MediatR;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Auth.DeleteAccount;

public class DeleteAccountCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher) : IRequestHandler<DeleteAccountCommand>
{
    public async Task Handle(DeleteAccountCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.CurrentPassword))
        {
            throw new ValidationException(
                [new ValidationFailure(nameof(request.CurrentPassword), "Current password is required.")]);
        }

        var user = await users.GetByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException("User not found.");

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new ValidationException(
                [new ValidationFailure(nameof(request.CurrentPassword), "Current password is incorrect.")]);
        }

        if (!await users.TryDeleteAsync(user.Id, user.PasswordHash, ct))
        {
            throw new ConflictException("The account changed while deleting. Please try again.");
        }
    }
}
