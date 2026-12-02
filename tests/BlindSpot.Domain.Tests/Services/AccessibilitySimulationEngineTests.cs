using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.Services;
using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Domain.Tests.Services;

public sealed class AccessibilitySimulationEngineTests
{
    private readonly DateOnly _start = new(2027, 1, 1);

    private readonly PedestrianNetwork _network;

    private readonly PedestrianNode _origin;

    private readonly PedestrianSegment _shortRoute;
    private readonly PedestrianSegment _alternative;

    private readonly AccessibilityProfile _profile;

    public AccessibilitySimulationEngineTests()
    {
        var zone = new UrbanZone(
            "Centro", "Rosario", "Argentina");

        _network = new PedestrianNetwork(zone);

        _origin = new PedestrianNode(
            zone.Id, new GeoCoordinate(0, 0));

        var destination = new PedestrianNode(
            zone.Id, new GeoCoordinate(0, 1));

        var intermediate = new PedestrianNode(
            zone.Id, new GeoCoordinate(1, 0));

        _network.AddNode(_origin);
        _network.AddNode(destination);
        _network.AddNode(intermediate);

        _shortRoute = AddSegment(
            _origin, destination, 100);

        _alternative = AddSegment(
            _origin, intermediate, 100);

        AddSegment(intermediate, destination, 100);

        _network.AddDestination(
            new Destination(
                destination,
                "Hospital",
                DestinationType.Hospital,
                true));

        _profile = new AccessibilityProfile(
            "Wheelchair",
            MobilityType.Wheelchair,
            minimumWidthMeters: 1.2,
            maximumSteps: 0);
    }

    private PedestrianSegment AddSegment(
        PedestrianNode from,
        PedestrianNode to,
        double distance)
    {
        var segment = new PedestrianSegment(
            from, to, distance,
            SegmentType.Sidewalk,
            new AccessibilityAttributes(
                widthMeters: 1.8,
                stepCount: 0,
                hasObstacle: false),
            VerificationStatus.Verified);

        _network.AddSegment(segment);

        return segment;
    }

    private Scenario CreateScenario()
    {
        return new Scenario(
            _network.Zone.Id,
            "Simulation",
            _start,
            _start.AddDays(3));
    }

    private void AddClosure(
        Scenario scenario,
        Guid segmentId,
        int duration = 1)
    {
        scenario.AddIntervention(
            new UrbanIntervention(
                scenario.Id,
                "Work",
                InterventionType.SidewalkRepair,
                _start,
                duration,
                new[] { segmentId }));
    }

    private ScenarioSimulationResult Simulate(
        Scenario scenario)
    {
        return new AccessibilitySimulationEngine().Simulate(
            _network,
            scenario,
            new[] { _profile },
            new[] { _origin.Id });
    }

    [Fact]
    public void Without_Closures_Ari_Should_Be_100()
    {
        var result = Simulate(CreateScenario());

        Assert.Equal(3, result.Days.Count);

        Assert.All(result.Days, day =>
            Assert.Equal(100d, day.Indicator.Ari));
    }

    [Fact]
    public void Alternative_Route_Should_Retain_Accessibility()
    {
        var scenario = CreateScenario();

        AddClosure(scenario, _shortRoute.Id);

        var result = Simulate(scenario);
        var day = result.Days[0];

        Assert.Equal(100d, day.Indicator.Ari);

        var route = Assert.Single(day.Routes);

        Assert.Equal(100d, route.AdditionalDistanceMeters);
        Assert.False(route.IsLost);
    }

    [Fact]
    public void Simultaneous_Closures_Should_Cause_Loss()
    {
        var scenario = CreateScenario();

        AddClosure(scenario, _shortRoute.Id);
        AddClosure(scenario, _alternative.Id);

        var result = Simulate(scenario);
        var day = result.Days[0];

        Assert.Equal(0d, day.Indicator.Ari);
        Assert.Equal(1, day.Indicator.LostPairs);
        Assert.Equal(0d, day.EssentialDestinationIndicator.Ari);

        Assert.True(Assert.Single(day.Routes).IsLost);
    }

    [Fact]
    public void Accessibility_Should_Recover_After_Work()
    {
        var scenario = CreateScenario();

        AddClosure(scenario, _shortRoute.Id);
        AddClosure(scenario, _alternative.Id);

        var result = Simulate(scenario);

        Assert.Equal(0d, result.Days[0].Indicator.Ari);
        Assert.Equal(100d, result.Days[1].Indicator.Ari);
        Assert.Equal(100d, result.Days[2].Indicator.Ari);
    }

    [Fact]
    public void Should_Reject_Unknown_Blocked_Segment()
    {
        var scenario = CreateScenario();

        AddClosure(scenario, Guid.NewGuid());

        Assert.Throws<ArgumentException>(
            () => Simulate(scenario));
    }
}
