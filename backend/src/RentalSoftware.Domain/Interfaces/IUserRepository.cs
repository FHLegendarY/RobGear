using RentalSoftware.Domain.Entities;

namespace RentalSoftware.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> HasSessionVersionAsync(Guid id, Guid? sessionVersion, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task<bool> TryUpdatePasswordHashAsync(Guid id, string currentHash, string newHash, CancellationToken ct = default);
    Task<bool> TryUpdateEmailAsync(
        Guid id, string currentEmail, string currentHash, string newEmail, CancellationToken ct = default);
    Task<bool> TryDeleteAsync(Guid id, string currentHash, CancellationToken ct = default);
    Task<bool> TryIssuePasswordResetAsync(
        Guid id, string email, string currentHash, string tokenHash, DateTime expiresAt,
        DateTime cooldownCutoff, CancellationToken ct = default);
    Task<bool> HasActivePasswordResetAsync(string tokenHash, DateTime now, CancellationToken ct = default);
    Task<bool> TryResetPasswordAsync(
        string tokenHash, string newPasswordHash, Guid sessionVersion, DateTime now, CancellationToken ct = default);
}