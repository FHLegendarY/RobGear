using RentalSoftware.Domain.Enums;

namespace RentalSoftware.Domain.Entities;

public class User
{
    public const int DisplayNameMaxLength = 80;

    public Guid Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string? DisplayName { get; private set; }
    public string? SubscriptionPlan { get; private set; }
    public DateTime? SubscriptionExpiresAt { get; private set; }
    public string PasswordHash { get; private set; } = null!;
    public string? PasswordResetTokenHash { get; private set; }
    public DateTime? PasswordResetExpiresAt { get; private set; }
    public Guid? SessionVersion { get; private set; }
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();

    private User() { }

    public User(string email, string passwordHash, UserRole role, string? displayName = null)
    {
        Id = Guid.NewGuid();
        Email = email;
        DisplayName = displayName;
        PasswordHash = passwordHash;
        Role = role;
        CreatedAt = DateTime.UtcNow;
    }

    public void ChangeDisplayName(string displayName) => DisplayName = displayName.Trim();
}