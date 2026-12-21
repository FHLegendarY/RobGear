using Microsoft.EntityFrameworkCore;
using Npgsql;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Entities;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db) => _db = db;

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<bool> HasSessionVersionAsync(Guid id, Guid? sessionVersion, CancellationToken ct = default) =>
        _db.Users.AnyAsync(user => user.Id == id && user.SessionVersion == sessionVersion, ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default) =>
        _db.Users.AnyAsync(u => u.Email == email, ct);

    public async Task<bool> TryUpdatePasswordHashAsync(
        Guid id, string currentHash, string newHash, CancellationToken ct = default) =>
        await _db.Users
            .Where(user => user.Id == id && user.PasswordHash == currentHash)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(user => user.PasswordHash, newHash)
                .SetProperty(user => user.PasswordResetTokenHash, (string?)null)
                .SetProperty(user => user.PasswordResetExpiresAt, (DateTime?)null), ct) == 1;

    public async Task<bool> TryUpdateEmailAsync(
        Guid id, string currentEmail, string currentHash, string newEmail, CancellationToken ct = default)
    {
        try
        {
            return await _db.Users
                .Where(user => user.Id == id && user.Email == currentEmail && user.PasswordHash == currentHash)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(user => user.Email, newEmail)
                    .SetProperty(user => user.PasswordResetTokenHash, (string?)null)
                    .SetProperty(user => user.PasswordResetExpiresAt, (DateTime?)null), ct) == 1;
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new ConflictException("That email address is already in use.");
        }
    }

    public async Task<bool> TryDeleteAsync(Guid id, string currentHash, CancellationToken ct = default) =>
        await _db.Users
            .Where(user => user.Id == id && user.PasswordHash == currentHash)
            .ExecuteDeleteAsync(ct) == 1;

    public async Task<bool> TryIssuePasswordResetAsync(
        Guid id, string email, string currentHash, string tokenHash, DateTime expiresAt,
        DateTime cooldownCutoff, CancellationToken ct = default) =>
        await _db.Users
            .Where(user => user.Id == id && user.Email == email && user.PasswordHash == currentHash
                && (user.PasswordResetExpiresAt == null || user.PasswordResetExpiresAt <= cooldownCutoff))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(user => user.PasswordResetTokenHash, tokenHash)
                .SetProperty(user => user.PasswordResetExpiresAt, (DateTime?)expiresAt), ct) == 1;

    public Task<bool> HasActivePasswordResetAsync(string tokenHash, DateTime now, CancellationToken ct = default) =>
        _db.Users.AnyAsync(user => user.PasswordResetTokenHash == tokenHash && user.PasswordResetExpiresAt > now, ct);

    public async Task<bool> TryResetPasswordAsync(
        string tokenHash, string newPasswordHash, Guid sessionVersion, DateTime now, CancellationToken ct = default) =>
        await _db.Users
            .Where(user => user.PasswordResetTokenHash == tokenHash && user.PasswordResetExpiresAt > now)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(user => user.PasswordHash, newPasswordHash)
                .SetProperty(user => user.SessionVersion, (Guid?)sessionVersion)
                .SetProperty(user => user.PasswordResetTokenHash, (string?)null)
                .SetProperty(user => user.PasswordResetExpiresAt, (DateTime?)null), ct) == 1;

    public async Task AddAsync(User user, CancellationToken ct = default) =>
        await _db.Users.AddAsync(user, ct);
}