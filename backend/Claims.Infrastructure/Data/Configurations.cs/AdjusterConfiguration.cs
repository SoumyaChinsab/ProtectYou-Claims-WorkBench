using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.Infrastructure.Data.Configurations;

public class AdjusterConfiguration : IEntityTypeConfiguration<Adjuster>
{
    public void Configure(EntityTypeBuilder<Adjuster> builder)
    {
        builder.HasKey(a => a.AdjusterId);

        builder.Property(a => a.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(a => a.Email)
            .IsUnique();

        builder.HasOne(a => a.Market)
            .WithMany(m => m.Adjusters)
            .HasForeignKey(a => a.MarketId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasData(
    new Adjuster
    {
        AdjusterId = 1,
        FirstName = "Blessy",
        LastName = "Novina",
        Email = "blessy.novina@protectyou.com",
        MarketId = 1,
        IsActive = true
    },
    new Adjuster
    {
        AdjusterId = 2,
        FirstName = "Usha",
        LastName = "Pradeepthi",
        Email = "usha.pradeepthi@protectyou.com",
        MarketId = 2,
        IsActive = true
    },
    new Adjuster
    {
        AdjusterId = 3,
        FirstName = "Arjun",
        LastName = "Reddy",
        Email = "arjun.reddy@protectyou.com",
        MarketId = 3,
        IsActive = true
    },
    new Adjuster
    {
        AdjusterId = 4,
        FirstName = "soumya",
        LastName = "chinsab",
        Email = "soumya.chinsab@protectyou.com",
        MarketId = 4,
        IsActive = true
    },
    new Adjuster
    {
        AdjusterId = 5,
        FirstName = "Bindu",
        LastName = "Reddy",
        Email = "bindu.reddy@protectyou.com",
        MarketId = 5,
        IsActive = true
    },
    new Adjuster
    {
        AdjusterId = 6,
        FirstName = "Sophie",
        LastName = "Miller",
        Email = "sophie.miller@protectyou.com",
        MarketId = 6,
        IsActive = true
    }
);
    }
}