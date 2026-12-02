using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.Services;
using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Domain.Tests.Services;

public sealed class ExploratoryRoutingTests
{
    [Theory]
    [InlineData(AnalysisMode.Verified, false)]
    [InlineData(AnalysisMode.Exploratory, true)]
    public void Should_Respect_Analysis_Mode(
        AnalysisMode mode,
        bool expected)
    {
        var zone = new UrbanZone(
            "Rosario", "Rosario", "Argentina");

        var network = new PedestrianNetwork(zone);

        var a = new PedestrianNode(
            zone.Id, new GeoCoordinate(0, 0));

        var b = new PedestrianNode(
            zone.Id, new GeoCoordinate(0, 1));

        network.AddNode(a);
        network.AddNode(b);

        network.AddSegment(new PedestrianSegment(
            a, b, 100,
            SegmentType.Sidewalk,
            new AccessibilityAttributes(),
            VerificationStatus.Unverified));

        var profile = new AccessibilityProfile(
            "Wheelchair",
            MobilityType.Wheelchair,
            minimumWidthMeters: 1.2);

        var route = new DijkstraPathfinder().FindRoute(
            network,
            a.Id,
            b.Id,
            profile,
            analysisMode: mode);

        Assert.Equal(expected, route.IsReachable);
    }

    [Fact]
    public void Exploratory_Mode_Must_Reject_Known_Barriers()
    {
        var zone = new UrbanZone(
            "Rosario", "Rosario", "Argentina");

        var network = new PedestrianNetwork(zone);

        var a = new PedestrianNode(
            zone.Id, new GeoCoordinate(0, 0));

        var b = new PedestrianNode(
            zone.Id, new GeoCoordinate(0, 1));

        network.AddNode(a);
        network.AddNode(b);

        network.AddSegment(new PedestrianSegment(
            a, b, 100,
            SegmentType.Sidewalk,
            new AccessibilityAttributes(
                widthMeters: 0.5,
                hasObstacle: true),
            VerificationStatus.Unverified));

        var profile = new AccessibilityProfile(
            "Wheelchair",
            MobilityType.Wheelchair,
            minimumWidthMeters: 1.2);

        var route = new DijkstraPathfinder().FindRoute(
            network,
            a.Id,
            b.Id,
            profile,
            analysisMode: AnalysisMode.Exploratory);

        Assert.False(route.IsReachable);
    }
}
