using BlindSpot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BlindSpot.Infrastructure.Geospatial;

public sealed class OsmDestinationUpdater(
    BlindSpotDbContext context,
    ILogger<OsmDestinationUpdater> logger)
{
    public async Task UpdateAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        var dataset = OsmReader.Read(path);

        var zones = await context.UrbanZones
            .Where(zone =>
                zone.Name == "Rosario Centro - OpenStreetMap V2")
            .Select(zone => zone.Id)
            .ToListAsync(cancellationToken);

        var destinations = await context.Destinations
            .Where(destination =>
                zones.Contains(destination.ZoneId))
            .ToListAsync(cancellationToken);

        int updated = 0;

        foreach (var destination in destinations)
        {
            var matches = dataset.Nodes.Values
                .Where(node =>
                    node.Tags.ContainsKey("amenity") &&
                    string.Equals(
                        node.Tags.GetValueOrDefault("name"),
                        destination.Name,
                        StringComparison.OrdinalIgnoreCase))
                .ToArray();

            if (matches.Length != 1)
                continue;

            var source = matches[0];

            destination.SetGeographicLocation(
                source.Latitude,
                source.Longitude,
                source.Id);

            updated++;
        }

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "OSM destination refresh completed. Updated: {Updated}",
            updated);
    }
}
