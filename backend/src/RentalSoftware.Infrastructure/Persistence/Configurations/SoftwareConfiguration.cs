using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RentalSoftware.Infrastructure.Persistence.Configurations;

public class SoftwareConfiguration : IEntityTypeConfiguration<Domain.Entities.Software>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Software> builder)
    {
        builder.ToTable("software");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");

        builder.Property(s => s.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(s => s.Description)
            .HasColumnName("description")
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(s => s.FileName)
            .HasColumnName("file_name")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(s => s.Version)
            .HasColumnName("version")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(s => s.SizeBytes)
            .HasColumnName("size_bytes")
            .IsRequired();

        builder.Property(s => s.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(s => s.IsPublished)
            .HasColumnName("is_published")
            .IsRequired();

        builder.HasIndex(s => s.IsPublished);
    }
}