using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.Infrastructure.Data.Configurations;

public class MarketConfiguration : IEntityTypeConfiguration<Market>
{
    public void Configure(EntityTypeBuilder<Market> builder)
    {
        builder.HasKey(m => m.MarketId);

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.CountryCode)
            .IsRequired()
            .HasMaxLength(2);

        builder.Property(m => m.CurrencyCode)
            .IsRequired()
            .HasMaxLength(3);

        builder.HasIndex(m => m.CountryCode);
        builder.HasData(
    new Market
    {
        MarketId = 1,
        Name = "United States",
        CountryCode = "US",
        CurrencyCode = "USD"
    },
    new Market
    {
        MarketId = 2,
        Name = "United Kingdom",
        CountryCode = "GB",
        CurrencyCode = "GBP"
    },
    new Market
    {
        MarketId = 3,
        Name = "India",
        CountryCode = "IN",
        CurrencyCode = "INR"
    },
    new Market
    {
        MarketId = 4,
        Name = "Australia",
        CountryCode = "AU",
        CurrencyCode = "AUD"
    },
    new Market
    {
        MarketId = 5,
        Name = "Canada",
        CountryCode = "CA",
        CurrencyCode = "CAD"
    },
    new Market
    {
        MarketId = 6,
        Name = "Germany",
        CountryCode = "DE",
        CurrencyCode = "EUR"
    }
);
    }
}