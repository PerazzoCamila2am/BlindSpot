using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlindSpot.Infrastructure.Geospatial;

public sealed class DemonstrationScenarioSeeder(
    BlindSpotDbContext context)
{
    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        const string name =
            "Demostracion - Obras en Corrientes y San Luis";

        var zone = await context.UrbanZones.SingleOrDefaultAsync(
            x => x.Name == "Rosario Centro - OpenStreetMap V2",
            cancellationToken);

        if (zone is null)
            return;

        if (await context.Scenarios.AnyAsync(
            x => x.ZoneId == zone.Id && x.Name == name,
            cancellationToken))
            return;

        var segments = await context.PedestrianSegments
            .Where(x => x.ZoneId == zone.Id)
            .ToListAsync(cancellationToken);

        var a = segments
            .Where(x => x.OsmWayId == 501756555)
            .MinBy(x => Math.Abs(x.DistanceMeters - 95.6));

        var b = segments
            .Where(x => x.OsmWayId == 683458052)
            .MinBy(x => Math.Abs(x.DistanceMeters - 8.4));

        if (a is null || b is null ||
            Math.Abs(a.DistanceMeters - 95.6) > 0.5 ||
            Math.Abs(b.DistanceMeters - 8.4) > 0.5)
            return;

        var scenario = new Scenario(
            zone.Id,
            name,
            new DateOnly(2026, 12, 18),
            new DateOnly(2026, 12, 25));

        scenario.AddIntervention(new UrbanIntervention(
            scenario.Id,
            "Reparacion de vereda - Corrientes",
            InterventionType.SidewalkRepair,
            new DateOnly(2026, 12, 19),
            2,
            new[] { a.Id }));

        scenario.AddIntervention(new UrbanIntervention(
            scenario.Id,
            "Reparacion de vereda - San Luis",
            InterventionType.SidewalkRepair,
            new DateOnly(2026, 12, 19),
            2,
            new[] { b.Id }));

        context.Scenarios.Add(scenario);

        await context.SaveChangesAsync(cancellationToken);
    }
}
