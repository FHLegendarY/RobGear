using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using RentalSoftware.Application.Auth.Dtos;
using RentalSoftware.Application.Auth.Login;
using RentalSoftware.Application.Auth.Register;
using RentalSoftware.Application.Common;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Entities;
using RentalSoftware.Domain.Enums;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Infrastructure.Persistence;

public class RegistrationVerificationService(
    AppDbContext db,
    IValidator<RegisterUserCommand> validator,
    IPasswordHasher passwordHasher,
    IPasswordResetEmailSender emailSender,
    JwtConfig jwtConfig,
    IJwtService jwt,
    IRefreshTokenRepository refreshTokens)
{
    public bool CanSendEmail => emailSender.IsConfigured;

    public async Task<Guid> StartAsync(RegisterUserCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        await validator.ValidateAndThrowAsync(request with { Email = email }, ct);
        if (email.Length > 320 || Encoding.UTF8.GetByteCount(request.Password) > 72)
        {
            throw new ConflictException("The email or password exceeds the allowed length.");
        }
        if (await db.Users.AnyAsync(user => user.Email == email, ct))
        {
            throw new ConflictException("An account already uses this email.");
        }

        var id = Guid.NewGuid();
        var code = RandomNumberGenerator.GetInt32(1_000_000).ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(15);
        var nextRequestCutoff = expiresAt.AddMinutes(-1);
        var passwordHash = passwordHasher.Hash(request.Password);
        var codeHash = HashCode(id, code);
        var displayName = request.DisplayName?.Trim();

        await db.Set<PendingRegistration>().Where(item => item.ExpiresAt <= now).ExecuteDeleteAsync(ct);
        var saved = await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO pending_registrations (email, id, password_hash, display_name, code_hash, expires_at, attempts_left)
            VALUES ({email}, {id}, {passwordHash}, {displayName}, {codeHash}, {expiresAt}, 5)
            ON CONFLICT (email) DO UPDATE SET
                id = EXCLUDED.id, password_hash = EXCLUDED.password_hash, display_name = EXCLUDED.display_name,
                code_hash = EXCLUDED.code_hash, expires_at = EXCLUDED.expires_at, attempts_left = EXCLUDED.attempts_left
            WHERE pending_registrations.expires_at <= {nextRequestCutoff}
            """, ct);
        if (saved != 1)
        {
            throw new ConflictException("Wait one minute before requesting another registration code.");
        }

        try
        {
            await emailSender.SendRegistrationCodeAsync(email, code, ct);
        }
        catch
        {
            await db.Set<PendingRegistration>().Where(item => item.Id == id).ExecuteDeleteAsync(CancellationToken.None);
            throw;
        }

        return id;
    }

    public async Task<AuthResult?> VerifyAsync(Guid id, string code, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var eligible = db.Set<PendingRegistration>()
            .Where(item => item.Id == id && item.ExpiresAt > now && item.AttemptsLeft > 0);
        var codeHash = HashCode(id, code);
        var matching = eligible.Where(item => item.CodeHash == codeHash);

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var pending = await matching.AsNoTracking().SingleOrDefaultAsync(ct);
        if (pending is null)
        {
            await eligible.ExecuteUpdateAsync(
                setters => setters.SetProperty(item => item.AttemptsLeft, item => item.AttemptsLeft - 1), ct);
            await transaction.CommitAsync(ct);
            return null;
        }
        if (await matching.ExecuteDeleteAsync(ct) != 1)
        {
            return null;
        }

        var user = new User(pending.Email, pending.PasswordHash, UserRole.User, pending.DisplayName);
        db.Users.Add(user);
        var session = await AuthSession.CreateAsync(user, jwt, refreshTokens, jwtConfig, ct);
        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException error) when (error.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new ConflictException("An account already uses this email.");
        }
        return session;
    }

    private string HashCode(Guid id, string code) => Convert.ToHexString(HMACSHA256.HashData(
        Encoding.UTF8.GetBytes(jwtConfig.Secret), Encoding.UTF8.GetBytes($"robgear-registration:{id:N}:{code}")));
}
