using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.Infrastructure.Data.Configurations;

public class ClaimEventConfiguration
    : IEntityTypeConfiguration<ClaimEvent>
{
    public void Configure(EntityTypeBuilder<ClaimEvent> builder)
    {
        builder.HasKey(e => e.EventId);

        builder.Property(e => e.EventType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(e => e.Location)
            .HasMaxLength(250);

        builder.Property(e => e.EventDate)
            .IsRequired();

        builder.HasIndex(e => e.EventDate);
        builder.HasData(
    new ClaimEvent
    {
        EventId = 1,
        EventType = "Vehicle Collision",
        EventDate = new DateTime(2026, 10, 15),
        Description = "Vehicle collision at a city intersection.",
        Location = "New York, USA"
    },
    new ClaimEvent
    {
        EventId = 2,
        EventType = "Vehicle Theft",
        EventDate = new DateTime(2026, 10, 20),
        Description = "Vehicle reported stolen from a parking area.",
        Location = "London, UK"
    },
    new ClaimEvent
    {
        EventId = 3,
        EventType = "Road Accident",
        EventDate = new DateTime(2026, 11, 2),
        Description = "Two-vehicle accident during heavy traffic.",
        Location = "Hyderabad, India"
    },
    new ClaimEvent
    {
        EventId = 4,
        EventType = "Property Fire",
        EventDate = new DateTime(2026, 10, 18),
        Description = "Fire damage reported at a residential property.",
        Location = "Sydney, Australia"
    },
    new ClaimEvent
    {
        EventId = 5,
        EventType = "Water Damage",
        EventDate = new DateTime(2026, 11, 5),
        Description = "Water leakage caused damage to the property.",
        Location = "Toronto, Canada"
    },
    new ClaimEvent
    {
        EventId = 6,
        EventType = "Storm Damage",
        EventDate = new DateTime(2026, 11, 12),
        Description = "Storm caused damage to the property's roof.",
        Location = "Berlin, Germany"
    }
);
    }
}