using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.Infrastructure.Data.Configurations;

public class PolicyConfiguration : IEntityTypeConfiguration<Policy>
{
    public void Configure(EntityTypeBuilder<Policy> builder)
    {
        builder.HasKey(p => p.PolicyId);

        builder.Property(p => p.PolicyNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(p => p.PolicyNumber)
            .IsUnique();

        builder.Property(p => p.PolicyType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.CoverageLimit)
            .HasPrecision(18, 2);

        builder.Property(p => p.Deductible)
            .HasPrecision(18, 2);

        builder.HasOne(p => p.Market)
            .WithMany(m => m.Policies)
            .HasForeignKey(p => p.MarketId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasData(
    new Policy
    {
        PolicyId = 1,
        PolicyNumber = "POL-US-001",
        PolicyType = "Motor",
        CoverageLimit = 50000,
        Deductible = 500,
        EffectiveDate = new DateTime(2026, 1, 1),
        ExpiryDate = new DateTime(2026, 12, 31),
        MarketId = 1
    },
    new Policy
    {
        PolicyId = 2,
        PolicyNumber = "POL-US-002",
        PolicyType = "Property",
        CoverageLimit = 250000,
        Deductible = 1000,
        EffectiveDate = new DateTime(2026, 1, 1),
        ExpiryDate = new DateTime(2026, 12, 31),
        MarketId = 1
    },
    new Policy
{
    PolicyId = 3,
    PolicyNumber = "POL-GB-001",
    PolicyType = "Motor",
    CoverageLimit = 40000,
    Deductible = 400,
    EffectiveDate = new DateTime(2026, 1, 1),
    ExpiryDate = new DateTime(2026, 12, 31),
    MarketId = 2
},
new Policy
{
    PolicyId = 4,
    PolicyNumber = "POL-GB-002",
    PolicyType = "Property",
    CoverageLimit = 200000,
    Deductible = 800,
    EffectiveDate = new DateTime(2026, 1, 1),
    ExpiryDate = new DateTime(2026, 12, 31),
    MarketId = 2
},
new Policy
{
    PolicyId = 5,
    PolicyNumber = "POL-IN-001",
    PolicyType = "Motor",
    CoverageLimit = 3000000,
    Deductible = 5000,
    EffectiveDate = new DateTime(2026, 1, 1),
    ExpiryDate = new DateTime(2026, 12, 31),
    MarketId = 3
},
new Policy
{
    PolicyId = 6,
    PolicyNumber = "POL-IN-002",
    PolicyType = "Property",
    CoverageLimit = 10000000,
    Deductible = 10000,
    EffectiveDate = new DateTime(2026, 1, 1),
    ExpiryDate = new DateTime(2026, 12, 31),
    MarketId = 3
},
new Policy
{
    PolicyId = 7,
    PolicyNumber = "POL-AU-001",
    PolicyType = "Motor",
    CoverageLimit = 60000,
    Deductible = 600,
    EffectiveDate = new DateTime(2026, 1, 1),
    ExpiryDate = new DateTime(2026, 12, 31),
    MarketId = 4
},
new Policy
{
    PolicyId = 8,
    PolicyNumber = "POL-AU-002",
    PolicyType = "Property",
    CoverageLimit = 300000,
    Deductible = 1200,
    EffectiveDate = new DateTime(2026, 1, 1),
    ExpiryDate = new DateTime(2026, 12, 31),
    MarketId = 4
},
new Policy
{
    PolicyId = 9,
    PolicyNumber = "POL-CA-001",
    PolicyType = "Motor",
    CoverageLimit = 55000,
    Deductible = 550,
    EffectiveDate = new DateTime(2026, 1, 1),
    ExpiryDate = new DateTime(2026, 12, 31),
    MarketId = 5
},
new Policy
{
    PolicyId = 10,
    PolicyNumber = "POL-CA-002",
    PolicyType = "Property",
    CoverageLimit = 275000,
    Deductible = 1100,
    EffectiveDate = new DateTime(2026, 1, 1),
    ExpiryDate = new DateTime(2026, 12, 31),
    MarketId = 5
},
new Policy
{
    PolicyId = 11,
    PolicyNumber = "POL-DE-001",
    PolicyType = "Motor",
    CoverageLimit = 45000,
    Deductible = 450,
    EffectiveDate = new DateTime(2026, 1, 1),
    ExpiryDate = new DateTime(2026, 12, 31),
    MarketId = 6
},
new Policy
{
    PolicyId = 12,
    PolicyNumber = "POL-DE-002",
    PolicyType = "Property",
    CoverageLimit = 225000,
    Deductible = 900,
    EffectiveDate = new DateTime(2026, 1, 1),
    ExpiryDate = new DateTime(2026, 12, 31),
    MarketId = 6
}
);
    }
}