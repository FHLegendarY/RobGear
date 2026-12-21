using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentalSoftware.Domain.Entities;

namespace RentalSoftware.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");

        builder.Property(u => u.Email)
            .HasColumnName("email")
            .HasMaxLength(320)
            .IsRequired();

        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.DisplayName)
            .HasColumnName("display_name")
            .HasMaxLength(User.DisplayNameMaxLength);

        builder.Property(u => u.SubscriptionPlan)
            .HasColumnName("subscription_plan")
            .HasMaxLength(32);
        builder.Property(u => u.SubscriptionExpiresAt).HasColumnName("subscription_expires_at");

        builder.Property(u => u.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(u => u.PasswordResetTokenHash)
            .HasColumnName("password_reset_token_hash")
            .HasMaxLength(64);
        builder.HasIndex(u => u.PasswordResetTokenHash).IsUnique();

        builder.Property(u => u.PasswordResetExpiresAt).HasColumnName("password_reset_expires_at");
        builder.Property(u => u.SessionVersion).HasColumnName("session_version");

        builder.Property(u => u.Role)
            .HasColumnName("role")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(u => u.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.HasMany(u => u.RefreshTokens)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}