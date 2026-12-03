using BlindSpot.Domain.Enums;
using BlindSpot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BlindSpot.Infrastructure.Geospatial;

public sealed class OsmAccessibilityUpdater(
    BlindSpotDbContext context,
    ILogger<OsmAccessibilityUpdater> logger)
{
    public async Task UpdateAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        var dataset = OsmReader.Read(path);

        var ways = dataset.Ways.ToDictionary(
            way => way.Id);

        var segments = await context.PedestrianSegments
            .Where(segment => segment.OsmWayId != null)
            .ToListAsync(cancellationToken);

        int updated = 0;

        foreach (var segment in segments)
        {
            if (segment.OsmWayId is not long osmId)
                continue;

            if (!ways.TryGetValue(osmId, out var way))
                continue;

            if (segment.IsEstimatedGeometry || segment.VerificationStatus == VerificationStatus.Verified)
                continue;

            segment.UpdateAccessibility(
                OsmAccessibilityMapper.Map(way.Tags));

            updated++;
        }

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "OSM accessibility refresh completed. Segments: {Updated}",
            updated);
    }
}

