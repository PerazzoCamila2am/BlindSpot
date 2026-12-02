using BlindSpot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlindSpot.Infrastructure.Persistence;

public sealed class BlindSpotDbContext : DbContext
{
    public BlindSpotDbContext(
        DbContextOptions<BlindSpotDbContext> options)
        : base(options)
    {
    }

    public DbSet<UrbanZone> UrbanZones => Set<UrbanZone>();

    public DbSet<PedestrianNode> PedestrianNodes =>
        Set<PedestrianNode>();

    public DbSet<PedestrianSegment> PedestrianSegments =>
        Set<PedestrianSegment>();

    public DbSet<Destination> Destinations =>
        Set<Destination>();

    public DbSet<AccessibilityProfile> AccessibilityProfiles =>
        Set<AccessibilityProfile>();

    public DbSet<Scenario> Scenarios =>
        Set<Scenario>();

    public DbSet<UrbanIntervention> UrbanInterventions =>
        Set<UrbanIntervention>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(BlindSpotDbContext).Assembly);
    }
}
