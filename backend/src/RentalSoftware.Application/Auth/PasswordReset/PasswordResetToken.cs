using System.Security.Cryptography;
using System.Text;

namespace RentalSoftware.Application.Auth.PasswordReset;

internal static class PasswordResetToken
{
    public const int LifetimeMinutes = 30;

    public static string Generate() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();

    public static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
