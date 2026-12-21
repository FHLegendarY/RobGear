namespace RentalSoftware.Application.Common;

public class JwtConfig
{
    public const string SessionVersionClaim = "session_version";

    public string Secret { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int AccessTokenMinutes { get; init; } = 15;
    public int RefreshTokenDays { get; init; } = 7;
}