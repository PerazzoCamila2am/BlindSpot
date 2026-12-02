using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.Services;
using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Domain.Tests.Services;

public sealed class DijkstraPathfinderTests
{
    private readonly PedestrianNetwork _network;

    private readonly PedestrianNode _a;
    private readonly PedestrianNode _b;
    private readonly PedestrianNode _c;
    private readonly PedestrianNode _d;

    private readonly PedestrianSegment _ab;
    private readonly PedestrianSegment _ac;

    private readonly AccessibilityProfile _profile;

    public DijkstraPathfinderTests()
    {
        var zone = new UrbanZone(
            "Centro", "Rosario", "Argentina");

        _network = new PedestrianNetwork(zone);

        _a = CreateNode(zone.Id, 0, 0);
        _b = CreateNode(zone.Id, 0, 1);
        _c = CreateNode(zone.Id, 1, 0);
        _d = CreateNode(zone.Id, 1, 1);

        _network.AddNode(_a);
        _network.AddNode(_b);
        _network.AddNode(_c);
        _network.AddNode(_d);

        _ab = AddSegment(_a, _b, 100);
        AddSegment(_b, _d, 100);

        _ac = AddSegment(_a, _c, 150);
        AddSegment(_c, _d, 150);

        _profile = new AccessibilityProfile(
            "Pedestrian",
            MobilityType.StandardPedestrian);
    }

    [Fact]
    public void Should_Find_Shortest_Path()
    {
        var pathfinder = new DijkstraPathfinder();

        var result = pathfinder.FindRoute(
            _network, _a.Id, _d.Id, _profile);

        Assert.True(result.IsReachable);
        Assert.Equal(200d, result.DistanceMeters);
        Assert.Equal(3, result.NodeIds.Count);
        Assert.Equal(2, result.SegmentIds.Count);
    }

    [Fact]
    public void Should_Find_Alternative_When_Segment_Is_Blocked()
    {
        var pathfinder = new DijkstraPathfinder();

        var result = pathfinder.FindRoute(
            _network,
            _a.Id,
            _d.Id,
            _profile,
            new HashSet<Guid> { _ab.Id });

        Assert.True(result.IsReachable);
        Assert.Equal(300d, result.DistanceMeters);
        Assert.DoesNotContain(_ab.Id, result.SegmentIds);
    }

    [Fact]
    public void Should_Report_Unreachable_Destination()
    {
        var pathfinder = new DijkstraPathfinder();

        var result = pathfinder.FindRoute(
            _network,
            _a.Id,
            _d.Id,
            _profile,
            new HashSet<Guid> { _ab.Id, _ac.Id });

        Assert.False(result.IsReachable);
        Assert.Null(result.DistanceMeters);
        Assert.Empty(result.NodeIds);
    }

    [Fact]
    public void Should_Support_Bidirectional_Connections()
    {
        var pathfinder = new DijkstraPathfinder();

        var result = pathfinder.FindRoute(
            _network, _d.Id, _a.Id, _profile);

        Assert.True(result.IsReachable);
        Assert.Equal(200d, result.DistanceMeters);
    }

    [Fact]
    public void Should_Return_Zero_Distance_For_Same_Node()
    {
        var pathfinder = new DijkstraPathfinder();

        var result = pathfinder.FindRoute(
            _network, _a.Id, _a.Id, _profile);

        Assert.True(result.IsReachable);
        Assert.Equal(0d, result.DistanceMeters);
        Assert.Single(result.NodeIds);
        Assert.Empty(result.SegmentIds);
    }

    [Fact]
    public void Should_Reject_Unknown_Node()
    {
        var pathfinder = new DijkstraPathfinder();

        Assert.Throws<ArgumentException>(() =>
            pathfinder.FindRoute(
                _network,
                Guid.NewGuid(),
                _d.Id,
                _profile));
    }

    [Fact]
    public void Should_Respect_Mobility_Profile()
    {
        var wheelchair = new AccessibilityProfile(
            "Wheelchair",
            MobilityType.Wheelchair,
            minimumWidthMeters: 1.2);

        var pathfinder = new DijkstraPathfinder();

        var result = pathfinder.FindRoute(
            _network, _a.Id, _d.Id, wheelchair);

        Assert.True(result.IsReachable);
        Assert.Equal(300d, result.DistanceMeters);
    }

    [Fact]
    public void Should_Exclude_Unverified_Segments()
    {
        var shortcut = new PedestrianSegment(
            _a, _d, 10,
            SegmentType.Sidewalk,
            new AccessibilityAttributes(
                hasObstacle: false),
            VerificationStatus.Unverified);

        _network.AddSegment(shortcut);

        var result = new DijkstraPathfinder().FindRoute(
            _network, _a.Id, _d.Id, _profile);

        Assert.Equal(200d, result.DistanceMeters);
        Assert.DoesNotContain(
            shortcut.Id, result.SegmentIds);
    }

    private static PedestrianNode CreateNode(
        Guid zoneId, double latitude, double longitude)
    {
        return new PedestrianNode(
            zoneId,
            new GeoCoordinate(latitude, longitude));
    }

    private PedestrianSegment AddSegment(
        PedestrianNode from,
        PedestrianNode to,
        double distance)
    {
        var segment = new PedestrianSegment(
            from,
            to,
            distance,
            SegmentType.Sidewalk,
            new AccessibilityAttributes(
                widthMeters: distance == 100 ? 0.8 : 1.8,
                slopePercentage: 3,
                stepCount: 0,
                hasObstacle: false,
                hasCurbRamp: true,
                isSurfaceStable: true),
            VerificationStatus.Verified);

        _network.AddSegment(segment);

        return segment;
    }
}
