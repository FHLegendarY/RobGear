using Microsoft.Extensions.Options;

namespace RentalSoftware.Api.Common;

public class CookieConfig
{
    public bool Secure { get; set; } = true;
}

public class CookieService
{
    public const string AccessTokenCookie = "access_token";
    public const string RefreshTokenCookie = "refresh_token";

    private readonly CookieConfig _config;
    private readonly int _accessMinutes;

    public CookieService(IOptions<CookieConfig> config, IConfiguration configuration)
    {
        _config = config.Value;
        _accessMinutes = int.TryParse(configuration["Jwt:AccessTokenMinutes"], out var m) ? m : 15;
    }

    public void SetAuthCookies(
        HttpResponse response,
        string accessToken,
        string refreshToken,
        DateTime refreshExpiresUtc)
    {
        response.Cookies.Append(AccessTokenCookie, accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = _config.Secure,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = DateTimeOffset.UtcNow.AddMinutes(_accessMinutes)
        });

        response.Cookies.Append(RefreshTokenCookie, refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = _config.Secure,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = new DateTimeOffset(refreshExpiresUtc, TimeSpan.Zero)
        });
    }

    public void ClearAuthCookies(HttpResponse response)
    {
        response.Cookies.Delete(AccessTokenCookie, new CookieOptions { Path = "/" });
        response.Cookies.Delete(RefreshTokenCookie, new CookieOptions { Path = "/" });
    }

    public string? GetRefreshToken(HttpRequest request)
    {
        return request.Cookies.TryGetValue(RefreshTokenCookie, out var token) ? token : null;
    }
}