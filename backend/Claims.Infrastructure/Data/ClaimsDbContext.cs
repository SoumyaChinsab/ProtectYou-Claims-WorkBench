
using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Claims.Infrastructure.Data;

public class ClaimsDbContext : DbContext
{
    public ClaimsDbContext(DbContextOptions<ClaimsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Claimant> Claimants => Set<Claimant>();
    public DbSet<Policy> Policies => Set<Policy>();
    public DbSet<ClaimEvent> ClaimEvents => Set<ClaimEvent>();
    public DbSet<Market> Markets => Set<Market>();
    public DbSet<Adjuster> Adjusters => Set<Adjuster>();
    public DbSet<Repairer> Repairers => Set<Repairer>();
    public DbSet<ClaimRepairer> ClaimRepairers => Set<ClaimRepairer>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<ClaimActivity> ClaimActivities => Set<ClaimActivity>();
    public DbSet<ClaimCommunication> ClaimCommunications => Set<ClaimCommunication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.ApplyConfigurationsFromAssembly(
        typeof(ClaimsDbContext).Assembly);
}
}
