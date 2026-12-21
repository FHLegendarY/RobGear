using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RentalSoftware.Infrastructure.Persistence.Configurations;

public class PendingRegistrationConfiguration : IEntityTypeConfiguration<PendingRegistration>
{
    public void Configure(EntityTypeBuilder<PendingRegistration> builder)
    {
        builder.ToTable("pending_registrations");
        builder.HasKey(pending => pending.Email);
        builder.Property(pending => pending.Email).HasColumnName("email").HasMaxLength(320);
        builder.Property(pending => pending.Id).HasColumnName("id");
        builder.HasIndex(pending => pending.Id).IsUnique();
        builder.Property(pending => pending.PasswordHash).HasColumnName("password_hash").HasMaxLength(200);
        builder.Property(pending => pending.DisplayName).HasColumnName("display_name").HasMaxLength(80);
        builder.Property(pending => pending.CodeHash).HasColumnName("code_hash").HasMaxLength(64);
        builder.Property(pending => pending.ExpiresAt).HasColumnName("expires_at");
        builder.Property(pending => pending.AttemptsLeft).HasColumnName("attempts_left");
    }
}
