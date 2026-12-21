using Microsoft.AspNetCore.Authentication.JwtBearer;
using RentalSoftware.Api.Extensions;
using RentalSoftware.Application.Common;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Api.Common;

public static class JwtCookieEvents
{
    public static JwtBearerEvents Create() => new()
    {
        OnMessageReceived = context =>
        {
            if (context.Request.Cookies.TryGetValue(CookieService.AccessTokenCookie, out var token)
                && !string.IsNullOrEmpty(token))
            {
                context.Token = token;
            }
            return Task.CompletedTask;
        },
        OnTokenValidated = async context =>
        {
            var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
            var principal = context.Principal!;
            var rawVersion = principal.FindFirst(JwtConfig.SessionVersionClaim)?.Value;
            Guid? sessionVersion = Guid.TryParse(rawVersion, out var version) ? version : null;
            if (!await users.HasSessionVersionAsync(
                principal.GetUserId(), sessionVersion, context.HttpContext.RequestAborted))
            {
                context.Fail("User session is no longer active.");
            }
        }
    };
}