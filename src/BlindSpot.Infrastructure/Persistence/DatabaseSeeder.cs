using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.Services;
using BlindSpot.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace BlindSpot.Infrastructure.Persistence;

public sealed class DatabaseSeeder
{
    private readonly BlindSpotDbContext _context;

    public DatabaseSeeder(BlindSpotDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        if (!await _context.AccessibilityProfiles
            .AnyAsync(cancellationToken))
        {
            _context.AccessibilityProfiles.AddRange(
                DefaultAccessibilityProfiles.Create());
        }

        if (!await _context.UrbanZones.AnyAsync(
            zone => zone.Name == "Rosario Centro - Demo",
            cancellationToken))
        {
            var zone = new UrbanZone(
                "Rosario Centro - Demo",
                "Rosario",
                "Argentina");

            var a = new PedestrianNode(
                zone.Id,
                new GeoCoordinate(-32.9468, -60.6393));

            var b = new PedestrianNode(
                zone.Id,
                new GeoCoordinate(-32.9468, -60.6382));

            var c = new PedestrianNode(
                zone.Id,
                new GeoCoordinate(-32.9477, -60.6382));

            var d = new PedestrianNode(
                zone.Id,
                new GeoCoordinate(-32.9477, -60.6393));

            static AccessibilityAttributes CreateAccessible() =>
                new AccessibilityAttributes(
                widthMeters: 1.8,
                slopePercentage: 3,
                stepCount: 0,
                hasObstacle: false,
                hasCurbRamp: true,
                isSurfaceStable: true);

            var narrow = new AccessibilityAttributes(
                widthMeters: 0.8,
                slopePercentage: 4,
                stepCount: 0,
                hasObstacle: false,
                hasCurbRamp: true,
                isSurfaceStable: true);

            var network = new PedestrianNetwork(zone);

            network.AddNode(a);
            network.AddNode(b);
            network.AddNode(c);
            network.AddNode(d);

            network.AddSegment(new PedestrianSegment(
                a, b, 103,
                SegmentType.Sidewalk,
                CreateAccessible(),
                VerificationStatus.Verified));

            network.AddSegment(new PedestrianSegment(
                b, c, 100,
                SegmentType.PedestrianCrossing,
                CreateAccessible(),
                VerificationStatus.Verified));

            network.AddSegment(new PedestrianSegment(
                c, d, 103,
                SegmentType.Sidewalk,
                narrow,
                VerificationStatus.Verified));

            network.AddSegment(new PedestrianSegment(
                d, a, 100,
                SegmentType.Sidewalk,
                CreateAccessible(),
                VerificationStatus.Verified));

            network.AddSegment(new PedestrianSegment(
                a, c, 144,
                SegmentType.PedestrianPath,
                new AccessibilityAttributes(),
                VerificationStatus.Unknown));

            network.AddDestination(new Destination(
                c,
                "Centro de salud - Demo",
                DestinationType.HealthCenter,
                true));

            network.AddDestination(new Destination(
                b,
                "Farmacia - Demo",
                DestinationType.Pharmacy,
                true));

            network.AddDestination(new Destination(
                d,
                "Escuela - Demo",
                DestinationType.School));

            _context.UrbanZones.Add(zone);

            _context.PedestrianNodes.AddRange(
                network.Nodes);

            _context.PedestrianSegments.AddRange(
                network.Segments);

            _context.Destinations.AddRange(
                network.Destinations);
        }

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }
}

