using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Domain.Tests.Entities;

public sealed class DestinationTests
{
    private static PedestrianNode CreateNode()
    {
        return new PedestrianNode(
            Guid.NewGuid(),
            new GeoCoordinate(0, 0));
    }

    [Fact]
    public void Should_Create_Valid_Destination()
    {
        var node = CreateNode();

        var destination = new Destination(
            node,
            "Hospital Central",
            DestinationType.Hospital,
            true);

        Assert.NotEqual(Guid.Empty, destination.Id);
        Assert.Equal(node.ZoneId, destination.ZoneId);
        Assert.Equal(node.Id, destination.NodeId);
        Assert.Equal("Hospital Central", destination.Name);
        Assert.Equal(DestinationType.Hospital, destination.Type);
        Assert.True(destination.IsEssential);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Should_Reject_Invalid_Name(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Destination(
                CreateNode(),
                name!,
                DestinationType.Hospital));
    }

    [Fact]
    public void Should_Reject_Invalid_Type()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Destination(
                CreateNode(),
                "Hospital",
                (DestinationType)999));
    }

    [Fact]
    public void Should_Reject_Null_Node()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Destination(
                null!,
                "Hospital",
                DestinationType.Hospital));
    }
}
