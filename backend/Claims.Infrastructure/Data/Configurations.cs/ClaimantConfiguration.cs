using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.Infrastructure.Data.Configurations;

public class ClaimantConfiguration : IEntityTypeConfiguration<Claimant>
{
    public void Configure(EntityTypeBuilder<Claimant> builder)
    {
        builder.HasKey(c => c.ClaimantId);

        builder.Property(c => c.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Email)
            .HasMaxLength(150);

        builder.Property(c => c.Phone)
            .HasMaxLength(20);

        builder.Property(c => c.Address)
            .HasMaxLength(300);

        builder.HasIndex(c => c.Email);
        builder.HasData(
    new Claimant
    {
        ClaimantId = 1,
        FirstName = "Michael",
        LastName = "Johnson",
        Email = "michael.johnson@example.com",
        Phone = "+12025550101",
        Address = "New York, USA"
    },
    new Claimant
    {
        ClaimantId = 2,
        FirstName = "Sarah",
        LastName = "Williams",
        Email = "sarah.williams@example.com",
        Phone = "+442071234567",
        Address = "London, UK"
    },
    new Claimant
    {
        ClaimantId = 3,
        FirstName = "Rahul",
        LastName = "Sharma",
        Email = "rahul.sharma@example.com",
        Phone = "+919876543210",
        Address = "Hyderabad, India"
    },
    new Claimant
    {
        ClaimantId = 4,
        FirstName = "James",
        LastName = "Wilson",
        Email = "james.wilson@example.com",
        Phone = "+61291234567",
        Address = "Sydney, Australia"
    },
    new Claimant
    {
        ClaimantId = 5,
        FirstName = "Emily",
        LastName = "Brown",
        Email = "emily.brown@example.com",
        Phone = "+14165550123",
        Address = "Toronto, Canada"
    },
    new Claimant
    {
        ClaimantId = 6,
        FirstName = "Thomas",
        LastName = "Muller",
        Email = null,
        Phone = "+4915123456789",
        Address = "Berlin, Germany"
    }
);
    }
}