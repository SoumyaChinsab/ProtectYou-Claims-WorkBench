using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.Infrastructure.Data.Configurations;

public class ClaimCommunicationConfiguration
    : IEntityTypeConfiguration<ClaimCommunication>
{
    public void Configure(EntityTypeBuilder<ClaimCommunication> builder)
    {
        builder.HasKey(c => c.ClaimCommunicationId);

        builder.Property(c => c.RecipientType)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(c => c.RecipientName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.Message)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(c => c.SentAt)
            .IsRequired();

        // Claim relationship
        builder.HasOne(c => c.Claim)
            .WithMany(cl => cl.Communications)
            .HasForeignKey(c => c.ClaimId)
            .OnDelete(DeleteBehavior.Restrict);

        // Adjuster who recorded the communication
        builder.HasOne(c => c.Adjuster)
            .WithMany()
            .HasForeignKey(c => c.AdjusterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => new { c.ClaimId, c.SentAt });
    }
}