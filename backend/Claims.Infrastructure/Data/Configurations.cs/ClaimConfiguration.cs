
using Claims.Domain.Entities;
using Claims.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.Infrastructure.Data.Configurations;

public class ClaimConfiguration : IEntityTypeConfiguration<Claim>
{
    public void Configure(EntityTypeBuilder<Claim> builder)
    {
        // Primary key
        builder.HasKey(c => c.ClaimId);

        // Claim number
        builder.Property(c => c.ClaimNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(c => c.ClaimNumber)
            .IsUnique();

        // Financial properties
        builder.Property(c => c.EstimatedLiability)
            .HasPrecision(18, 2);

        builder.Property(c => c.PaidAmount)
            .HasPrecision(18, 2);

        // Optimistic concurrency
        builder.Property(c => c.Version)
            .IsConcurrencyToken();

        // Claim - Claimant relationship
        builder.HasOne(c => c.Claimant)
            .WithMany(c => c.Claims)
            .HasForeignKey(c => c.ClaimantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Claim - Policy relationship
        builder.HasOne(c => c.Policy)
            .WithMany(p => p.Claims)
            .HasForeignKey(c => c.PolicyId)
            .OnDelete(DeleteBehavior.Restrict);

        // Claim - Event relationship
        builder.HasOne(c => c.Event)
            .WithMany(e => e.Claims)
            .HasForeignKey(c => c.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        // Claim - Adjuster relationship
        builder.HasOne(c => c.Adjuster)
            .WithMany(a => a.Claims)
            .HasForeignKey(c => c.AdjusterId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasData(
    new Claim
    {
        ClaimId = 1,
        ClaimNumber = "CLM-2026-0001",
        ClaimType = ClaimType.Motor,
        Status = ClaimStatus.Submitted,
        ClaimantId = 1,
        PolicyId = 1,
        EventId = 1,
        AdjusterId = 1,
        ReportedDate = new DateTime(2026, 10, 16),
        EstimatedLiability = 12000,
        PaidAmount = 0,
        Version = Guid.Parse("11111111-1111-1111-1111-111111111111")
    },
    new Claim
    {
        ClaimId = 2,
        ClaimNumber = "CLM-2026-0002",
        ClaimType = ClaimType.Motor,
        Status = ClaimStatus.UnderReview,
        ClaimantId = 2,
        PolicyId = 3,
        EventId = 2,
        AdjusterId = 2,
        ReportedDate = new DateTime(2026, 10, 21),
        EstimatedLiability = 8000,
        PaidAmount = 0,
        Version = Guid.Parse("22222222-2222-2222-2222-222222222222")
    },
    new Claim
    {
        ClaimId = 3,
        ClaimNumber = "CLM-2026-0003",
        ClaimType = ClaimType.Motor,
        Status = ClaimStatus.Approved,
        ClaimantId = 3,
        PolicyId = 5,
        EventId = 3,
        AdjusterId = 3,
        ReportedDate = new DateTime(2026, 11, 3),
        EstimatedLiability = 150000,
        PaidAmount = 50000,
        Version = Guid.Parse("33333333-3333-3333-3333-333333333333")
    },
    new Claim
    {
        ClaimId = 4,
        ClaimNumber = "CLM-2026-0004",
        ClaimType = ClaimType.Property,
        Status = ClaimStatus.MoreInformationRequired,
        ClaimantId = 4,
        PolicyId = 8,
        EventId = 4,
        AdjusterId = 4,
        ReportedDate = new DateTime(2026, 10, 19),
        EstimatedLiability = 75000,
        PaidAmount = 0,
        Version = Guid.Parse("44444444-4444-4444-4444-444444444444")
    },
    new Claim
    {
        ClaimId = 5,
        ClaimNumber = "CLM-2026-0005",
        ClaimType = ClaimType.Property,
        Status = ClaimStatus.Settled,
        ClaimantId = 5,
        PolicyId = 10,
        EventId = 5,
        AdjusterId = 5,
        ReportedDate = new DateTime(2026, 11, 6),
        EstimatedLiability = 90000,
        PaidAmount = 85000,
        Version = Guid.Parse("55555555-5555-5555-5555-555555555555")
    },
    new Claim
    {
        ClaimId = 6,
        ClaimNumber = "CLM-2026-0006",
        ClaimType = ClaimType.Property,
        Status = ClaimStatus.Rejected,
        ClaimantId = 6,
        PolicyId = 12,
        EventId = 6,
        AdjusterId = 6,
        ReportedDate = new DateTime(2026, 11, 13),
        EstimatedLiability = 40000,
        PaidAmount = 0,
        Version = Guid.Parse("66666666-6666-6666-6666-666666666666")
    }
);
    }
}
