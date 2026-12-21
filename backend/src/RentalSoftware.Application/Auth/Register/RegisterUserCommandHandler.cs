using MediatR;
using RentalSoftware.Application.Auth.Dtos;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Entities;
using RentalSoftware.Domain.Enums;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Auth.Register;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, UserDto>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IUnitOfWork _uow;

    public RegisterUserCommandHandler(
        IUserRepository users,
        IPasswordHasher hasher,
        IUnitOfWork uow)
    {
        _users = users;
        _hasher = hasher;
        _uow = uow;
    }

    public async Task<UserDto> Handle(RegisterUserCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _users.ExistsByEmailAsync(email, ct))
        {
            throw new ConflictException($"User with email '{email}' already exists.");
        }

        var hash = _hasher.Hash(request.Password);
        var user = new User(email, hash, UserRole.User, request.DisplayName?.Trim());

        await _users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        return UserDto.FromEntity(user);
    }
}