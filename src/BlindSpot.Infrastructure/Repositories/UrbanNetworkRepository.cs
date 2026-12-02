using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Domain.Entities;
using BlindSpot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlindSpot.Infrastructure.Repositories;

public sealed class UrbanNetworkRepository
    : IUrbanNetworkRepository
{
    private readonly BlindSpotDbContext _context;

    public UrbanNetworkRepository(
        BlindSpotDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<UrbanZone>> GetZonesAsync(
        CancellationToken cancellationToken)
    {
        return await _context.UrbanZones
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<PedestrianNetwork?> GetNetworkAsync(
        Guid zoneId,
        CancellationToken cancellationToken)
    {
        var zone = await _context.UrbanZones
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.Id == zoneId,
                cancellationToken);

        if (zone is null)
        {
            return null;
        }

        var network = new PedestrianNetwork(zone);

        var nodes = await _context.PedestrianNodes
            .AsNoTracking()
            .Where(x => x.ZoneId == zoneId)
            .ToListAsync(cancellationToken);

        foreach (var node in nodes)
        {
            network.AddNode(node);
        }

        var segments = await _context.PedestrianSegments
            .AsNoTracking()
            .Where(x => x.ZoneId == zoneId)
            .ToListAsync(cancellationToken);

        foreach (var segment in segments)
        {
            network.AddSegment(segment);
        }

        var destinations = await _context.Destinations
            .AsNoTracking()
            .Where(x => x.ZoneId == zoneId)
            .ToListAsync(cancellationToken);

        foreach (var destination in destinations)
        {
            network.AddDestination(destination);
        }

        return network;
    }

    public async Task<IReadOnlyList<AccessibilityProfile>>
        GetProfilesAsync(
            CancellationToken cancellationToken)
    {
        return await _context.AccessibilityProfiles
            .AsNoTracking()
            .OrderBy(x => x.Type)
            .ToListAsync(cancellationToken);
    }
}
