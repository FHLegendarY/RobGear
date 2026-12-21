using FluentValidation;
using FluentValidation.Results;
using MediatR;
using RentalSoftware.Application.Auth.Dtos;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Auth.ChangeEmail;

public class ChangeEmailCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher) : IRequestHandler<ChangeEmailCommand, UserDto>
{
    public async Task<UserDto> Handle(ChangeEmailCommand request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException("User not found.");

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new ValidationException(
                [new ValidationFailure(nameof(request.CurrentPassword), "Current password is incorrect.")]);
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (email == user.Email)
        {
            return UserDto.FromEntity(user);
        }

        if (!await users.TryUpdateEmailAsync(user.Id, user.Email, user.PasswordHash, email, ct))
        {
            throw new ConflictException("The account changed while saving. Please try again.");
        }

        return UserDto.FromEntity(user) with { Email = email };
    }
}
