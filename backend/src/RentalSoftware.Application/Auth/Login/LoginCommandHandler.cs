using MediatR;
using RentalSoftware.Application.Auth.Dtos;
using RentalSoftware.Application.Common;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Entities;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Auth.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResult>
{
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtService _jwt;
    private readonly IUnitOfWork _uow;
    private readonly JwtConfig _jwtConfig;

    public LoginCommandHandler(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher hasher,
        IJwtService jwt,
        IUnitOfWork uow,
        JwtConfig jwtConfig)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _hasher = hasher;
        _jwt = jwt;
        _uow = uow;
        _jwtConfig = jwtConfig;
    }

    public async Task<AuthResult> Handle(LoginCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, ct);

        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        var session = await AuthSession.CreateAsync(user, _jwt, _refreshTokens, _jwtConfig, ct);
        await _uow.SaveChangesAsync(ct);
        return session;
    }
}
