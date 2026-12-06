using Files.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Files.Infrastructure.Persistence.EntityConfigurations;

internal sealed class UploadSessionConfiguration : IEntityTypeConfiguration<UploadSession>
{
    public void Configure(EntityTypeBuilder<UploadSession> builder)
    {
        builder.Property(x => x.FileId)
            .IsRequired();

        builder.Property(x => x.CreatedByUserId)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Purpose)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.OwnerType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.OwnerId)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.DeclaredContentType)
            .HasMaxLength(255)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.DeclaredSizeBytes)
            .IsRequired();

        builder.Property(x => x.IncomingKey)
            .HasMaxLength(1024)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.RejectionReason)
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.FileId).IsUnique();
        builder.HasIndex(x => x.IncomingKey).IsUnique();
    }
}