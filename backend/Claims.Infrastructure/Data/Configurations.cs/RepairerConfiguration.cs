using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.Infrastructure.Data.Configurations;

public class RepairerConfiguration : IEntityTypeConfiguration<Repairer>
{
    public void Configure(EntityTypeBuilder<Repairer> builder)
    {
        builder.HasKey(r => r.RepairerId);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(r => r.Email)
            .HasMaxLength(150);

        builder.Property(r => r.Phone)
            .HasMaxLength(20);

        builder.Property(r => r.Address)
            .HasMaxLength(300);

        builder.HasOne(r => r.Market)
            .WithMany(m => m.Repairers)
            .HasForeignKey(r => r.MarketId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => r.MarketId);
    }
}