using BlindSpot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BlindSpot.Infrastructure.Geospatial;

public sealed class OsmNetworkImporter
{
    private readonly BlindSpotDbContext _context;

    private readonly ILogger<OsmNetworkImporter> _logger;

    public OsmNetworkImporter(
        BlindSpotDbContext context,
        ILogger<OsmNetworkImporter> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task ImportAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        const string zoneName =
            "Rosario Centro - OpenStreetMap V2";

        if (await _context.UrbanZones.AnyAsync(
            zone => zone.Name == zoneName,
            cancellationToken))
        {
            _logger.LogInformation(
                "OSM zone already imported.");

            return;
        }

        var dataset = OsmReader.Read(path);

        var network = new OsmNetworkBuilder().Build(dataset);

        if (network.Segments.Count == 0)
        {
            throw new InvalidOperationException(
                "No pedestrian connections were found.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        _context.UrbanZones.Add(network.Zone);

        _context.PedestrianNodes.AddRange(network.Nodes);

        _context.PedestrianSegments.AddRange(network.Segments);

        _context.Destinations.AddRange(network.Destinations);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        _logger.LogInformation(
            "OSM import completed. Nodes: {Nodes}, " +
            "Segments: {Segments}, Destinations: {Destinations}",
            network.Nodes.Count,
            network.Segments.Count,
            network.Destinations.Count);
    }
}

