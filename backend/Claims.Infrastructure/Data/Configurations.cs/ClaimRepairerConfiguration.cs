using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Claims.Infrastructure.Data.Configurations;

public class ClaimRepairerConfiguration
    : IEntityTypeConfiguration<ClaimRepairer>
{
    public void Configure(EntityTypeBuilder<ClaimRepairer> builder)
    {
        // Composite primary key
        builder.HasKey(cr => new { cr.ClaimId, cr.RepairerId });

        builder.Property(cr => cr.AssignedAt)
            .IsRequired();

        // Claim relationship
        builder.HasOne(cr => cr.Claim)
            .WithMany(c => c.ClaimRepairers)
            .HasForeignKey(cr => cr.ClaimId)
            .OnDelete(DeleteBehavior.Cascade);

        // Repairer relationship
        builder.HasOne(cr => cr.Repairer)
            .WithMany(r => r.ClaimRepairers)
            .HasForeignKey(cr => cr.RepairerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}