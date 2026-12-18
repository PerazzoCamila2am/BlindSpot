using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlindSpot.Infrastructure.Geospatial;

public sealed class TransportDestinationImporter(
    BlindSpotDbContext context)
{
    public async Task ImportAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        var zone = await context.UrbanZones
            .SingleOrDefaultAsync(
                x => x.Name == "Rosario Centro - OpenStreetMap V2",
                cancellationToken);

        if (zone is null)
            return;

        var dataset = OsmReader.Read(path);

        var nodes = await context.PedestrianNodes
            .Where(x => x.ZoneId == zone.Id)
            .ToListAsync(cancellationToken);

        var existing = await context.Destinations
            .Where(x => x.ZoneId == zone.Id)
            .Select(x => x.OsmNodeId)
            .ToListAsync(cancellationToken);

        var stopIds = new HashSet<long>
        {
            3892422316,
            3933246401,
            4746024370,
            4746025107,
            4746025108,
            4746025348
        };

        foreach (var source in dataset.Nodes.Values)
        {
            if (!stopIds.Contains(source.Id) ||
                existing.Contains(source.Id))
                continue;

            if (source.Latitude < -32.9490 ||
                source.Latitude > -32.9460 ||
                source.Longitude < -60.6430 ||
                source.Longitude > -60.6380)
                continue;

            var nearest = nodes
                .Select(node => new
                {
                    Node = node,
                    Distance = GeographicDistance.Calculate(
                        node.Coordinate.Latitude,
                        node.Coordinate.Longitude,
                        source.Latitude,
                        source.Longitude)
                })
                .OrderBy(x => x.Distance)
                .FirstOrDefault();

            if (nearest is null || nearest.Distance > 40)
                continue;

            var name = source.Tags.GetValueOrDefault("name");

            if (string.IsNullOrWhiteSpace(name))
                continue;

            var destination = new Destination(
                nearest.Node,
                $"Parada de colectivo {name}",
                DestinationType.PublicTransport,
                true);

            destination.SetGeographicLocation(
                source.Latitude,
                source.Longitude,
                source.Id);

            context.Destinations.Add(destination);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
