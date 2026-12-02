using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Domain.Tests.Entities;

public sealed class PedestrianNetworkTests
{
    private readonly UrbanZone _zone =
        new("Centro", "Rosario", "Argentina");

    private PedestrianNode CreateNode()
    {
        return new PedestrianNode(
            _zone.Id,
            new GeoCoordinate(0, 0));
    }

    [Fact]
    public void Should_Add_Node()
    {
        var network = new PedestrianNetwork(_zone);
        var node = CreateNode();

        network.AddNode(node);

        Assert.Single(network.Nodes);
    }

    [Fact]
    public void Should_Reject_Duplicate_Node()
    {
        var network = new PedestrianNetwork(_zone);
        var node = CreateNode();

        network.AddNode(node);

        Assert.Throws<InvalidOperationException>(
            () => network.AddNode(node));
    }

    [Fact]
    public void Should_Reject_Node_From_Different_Zone()
    {
        var network = new PedestrianNetwork(_zone);

        var node = new PedestrianNode(
            Guid.NewGuid(),
            new GeoCoordinate(0, 0));

        Assert.Throws<InvalidOperationException>(
            () => network.AddNode(node));
    }

    [Fact]
    public void Should_Add_Valid_Segment()
    {
        var network = new PedestrianNetwork(_zone);

        var from = CreateNode();
        var to = CreateNode();

        network.AddNode(from);
        network.AddNode(to);

        var segment = new PedestrianSegment(
            from,
            to,
            100,
            SegmentType.Sidewalk,
            new AccessibilityAttributes());

        network.AddSegment(segment);

        Assert.Single(network.Segments);
    }

    [Fact]
    public void Should_Reject_Segment_With_Unregistered_Nodes()
    {
        var network = new PedestrianNetwork(_zone);

        var segment = new PedestrianSegment(
            CreateNode(),
            CreateNode(),
            100,
            SegmentType.Sidewalk,
            new AccessibilityAttributes());

        Assert.Throws<InvalidOperationException>(
            () => network.AddSegment(segment));
    }

    [Fact]
    public void Should_Add_Valid_Destination()
    {
        var network = new PedestrianNetwork(_zone);

        var node = CreateNode();

        network.AddNode(node);

        var destination = new Destination(
            node,
            "Hospital",
            DestinationType.Hospital,
            true);

        network.AddDestination(destination);

        Assert.Single(network.Destinations);
    }

    [Fact]
    public void Should_Reject_Destination_With_Unregistered_Node()
    {
        var network = new PedestrianNetwork(_zone);

        var destination = new Destination(
            CreateNode(),
            "Hospital",
            DestinationType.Hospital);

        Assert.Throws<InvalidOperationException>(
            () => network.AddDestination(destination));
    }
}
