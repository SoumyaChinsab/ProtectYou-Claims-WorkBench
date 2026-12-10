using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.Infrastructure.Data.Configurations;

public class ClaimActivityConfiguration
    : IEntityTypeConfiguration<ClaimActivity>
{
    public void Configure(EntityTypeBuilder<ClaimActivity> builder)
    {
        builder.HasKey(a => a.ClaimActivityId);

        builder.Property(a => a.ActivityType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        // Claim relationship
        builder.HasOne(a => a.Claim)
            .WithMany(c => c.Activities)
            .HasForeignKey(a => a.ClaimId)
            .OnDelete(DeleteBehavior.Restrict);

        // Adjuster who performed the activity
        builder.HasOne(a => a.Adjuster)
            .WithMany()
            .HasForeignKey(a => a.AdjusterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => new { a.ClaimId, a.CreatedAt });
    }
}