namespace RentalSoftware.Infrastructure.Persistence;

public class PendingRegistration
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string? DisplayName { get; set; }
    public string CodeHash { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public int AttemptsLeft { get; set; }
}
