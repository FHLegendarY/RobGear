using System.Security.Claims;

namespace RentalSoftware.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var raw = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        if (string.IsNullOrEmpty(raw) || !Guid.TryParse(raw, out var id))
        {
            throw new UnauthorizedAccessException("User id claim is missing or invalid.");
        }

        return id;
    }
}