using MediatR;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Auth.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IJwtService _jwt;
    private readonly IUnitOfWork _uow;

    public LogoutCommandHandler(
        IRefreshTokenRepository refreshTokens,
        IJwtService jwt,
        IUnitOfWork uow)
    {
        _refreshTokens = refreshTokens;
        _jwt = jwt;
        _uow = uow;
    }

    public async Task Handle(LogoutCommand request, CancellationToken ct)
    {
        var hash = _jwt.HashRefreshToken(request.RawRefreshToken);
        var token = await _refreshTokens.GetByHashAsync(hash, ct);
        if (token is not null && token.IsActive)
        {
            token.Revoke();
            await _uow.SaveChangesAsync(ct);
        }
    }
}