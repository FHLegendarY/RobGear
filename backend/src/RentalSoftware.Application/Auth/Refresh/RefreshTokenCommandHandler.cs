using MediatR;
using RentalSoftware.Application.Auth.Dtos;
using RentalSoftware.Application.Common;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Entities;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Auth.Refresh;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResult>
{
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IUserRepository _users;
    private readonly IJwtService _jwt;
    private readonly IUnitOfWork _uow;
    private readonly JwtConfig _jwtConfig;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokens,
        IUserRepository users,
        IJwtService jwt,
        IUnitOfWork uow,
        JwtConfig jwtConfig)
    {
        _refreshTokens = refreshTokens;
        _users = users;
        _jwt = jwt;
        _uow = uow;
        _jwtConfig = jwtConfig;
    }

    public async Task<AuthResult> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        var hash = _jwt.HashRefreshToken(request.RawRefreshToken);
        var existing = await _refreshTokens.GetByHashAsync(hash, ct);

        if (existing is null || !existing.IsActive)
        {
            throw new UnauthorizedException("Refresh token is invalid or expired.");
        }

        var user = await _users.GetByIdAsync(existing.UserId, ct)
            ?? throw new UnauthorizedException("User not found.");

        if (existing.SessionVersion != user.SessionVersion)
        {
            throw new UnauthorizedException("Refresh token is invalid or expired.");
        }

        // Rotate: revoke old, issue new
        existing.Revoke();

        var accessToken = _jwt.GenerateAccessToken(user);
        var rawRefresh = _jwt.GenerateRefreshToken();
        var refreshHash = _jwt.HashRefreshToken(rawRefresh);
        var refreshExpires = DateTime.UtcNow.AddDays(_jwtConfig.RefreshTokenDays);

        var newEntity = new RefreshToken(user.Id, refreshHash, refreshExpires, user.SessionVersion);
        await _refreshTokens.AddAsync(newEntity, ct);
        await _uow.SaveChangesAsync(ct);

        return new AuthResult(UserDto.FromEntity(user), accessToken, rawRefresh, refreshExpires);
    }
}