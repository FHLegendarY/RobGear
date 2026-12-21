using RentalSoftware.Application.Auth.Dtos;
using RentalSoftware.Application.Common;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Entities;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Auth.Login;

public static class AuthSession
{
    // Stage the refresh token so the caller can save it with other account changes.
    public static async Task<AuthResult> CreateAsync(
        User user, IJwtService jwt, IRefreshTokenRepository refreshTokens, JwtConfig jwtConfig, CancellationToken ct)
    {
        var accessToken = jwt.GenerateAccessToken(user);
        var rawRefresh = jwt.GenerateRefreshToken();
        var refreshHash = jwt.HashRefreshToken(rawRefresh);
        var refreshExpires = DateTime.UtcNow.AddDays(jwtConfig.RefreshTokenDays);

        var refreshEntity = new RefreshToken(user.Id, refreshHash, refreshExpires, user.SessionVersion);
        await refreshTokens.AddAsync(refreshEntity, ct);

        return new AuthResult(UserDto.FromEntity(user), accessToken, rawRefresh, refreshExpires);
    }
}
