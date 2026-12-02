using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.Services;
using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Domain.Tests.Services;

public sealed class CriticalSegmentAnalyzerTests
{
    private readonly PedestrianNetwork _network;

    private readonly PedestrianNode _a;
    private readonly PedestrianNode _b;
    private readonly PedestrianNode _c;

    private readonly PedestrianSegment _ab;
    private readonly PedestrianSegment _bc;

    private readonly AccessibilityProfile _profile;

    public CriticalSegmentAnalyzerTests()
    {
        var zone = new UrbanZone(
            "Centro", "Rosario", "Argentina");

        _network = new PedestrianNetwork(zone);

        _a = new PedestrianNode(
            zone.Id, new GeoCoordinate(0, 0));

        _b = new PedestrianNode(
            zone.Id, new GeoCoordinate(0, 1));

        _c = new PedestrianNode(
            zone.Id, new GeoCoordinate(0, 2));

        _network.AddNode(_a);
        _network.AddNode(_b);
        _network.AddNode(_c);

        _ab = AddSegment(_a, _b, 100);
        _bc = AddSegment(_b, _c, 100);

        _network.AddDestination(new Destination(
            _c,
            "Hospital",
            DestinationType.Hospital,
            true));

        _profile = new AccessibilityProfile(
            "Wheelchair",
            MobilityType.Wheelchair,
            minimumWidthMeters: 1.2);
    }

    [Fact]
    public void Should_Detect_Critical_Connection()
    {
        var result = Analyze();

        var segment = result.Single(
            item => item.SegmentId == _ab.Id);

        Assert.Equal(1, segment.LostPairs);
        Assert.Equal(1, segment.EssentialLostPairs);
        Assert.Equal(3L, segment.WeightedCost);
        Assert.Equal(0d, segment.Ari);
    }

    [Fact]
    public void Alternative_Route_Should_Preserve_Connectivity()
    {
        AddSegment(_a, _c, 300);

        var result = Analyze();

        var segment = result.Single(
            item => item.SegmentId == _ab.Id);

        Assert.Equal(0, segment.LostPairs);
        Assert.Equal(100d, segment.Ari);
        Assert.Equal(100d, segment.AdditionalDistanceMeters);
    }

    [Fact]
    public void Should_Identify_Multiple_Critical_Segments()
    {
        var result = Analyze();

        Assert.Equal(2, result.Count);

        Assert.Contains(result,
            item => item.SegmentId == _ab.Id);

        Assert.Contains(result,
            item => item.SegmentId == _bc.Id);

        Assert.All(result,
            item => Assert.Equal(1, item.LostPairs));
    }

    [Fact]
    public void Should_Reject_Unknown_Origin()
    {
        Assert.Throws<ArgumentException>(() =>
            new CriticalSegmentAnalyzer().Analyze(
                _network,
                new[] { _profile },
                new[] { Guid.NewGuid() }));
    }

    [Fact]
    public void Should_Exclude_Unknown_Segments()
    {
        var unknown = new PedestrianSegment(
            _a,
            _c,
            50,
            SegmentType.Sidewalk,
            new AccessibilityAttributes(),
            VerificationStatus.Unknown);

        _network.AddSegment(unknown);

        Assert.DoesNotContain(
            Analyze(),
            item => item.SegmentId == unknown.Id);
    }

    private IReadOnlyList<CriticalSegmentResult> Analyze()
    {
        return new CriticalSegmentAnalyzer().Analyze(
            _network,
            new[] { _profile },
            new[] { _a.Id });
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
                widthMeters: 1.8,
                hasObstacle: false),
            VerificationStatus.Verified);

        _network.AddSegment(segment);

        return segment;
    }
}
