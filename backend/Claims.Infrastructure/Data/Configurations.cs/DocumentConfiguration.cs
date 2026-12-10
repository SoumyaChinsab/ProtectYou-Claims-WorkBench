
using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.Infrastructure.Data.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.HasKey(d => d.DocumentId);

        builder.Property(d => d.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(d => d.StoredFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(d => d.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.StoragePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(d => d.FileSizeBytes)
            .IsRequired();

        builder.Property(d => d.UploadedAt)
            .IsRequired();

        // Claim relationship
        builder.HasOne(d => d.Claim)
            .WithMany(c => c.Documents)
            .HasForeignKey(d => d.ClaimId)
            .OnDelete(DeleteBehavior.Restrict);

        // Adjuster who uploaded the document
        builder.HasOne(d => d.UploadedByAdjuster)
            .WithMany()
            .HasForeignKey(d => d.UploadedByAdjusterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(d => d.ClaimId);
    }
}
