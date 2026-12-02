using BlindSpot.Domain.Entities;
using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Domain.Tests.Entities;

public sealed class PedestrianNodeTests
{
    [Fact]
    public void Should_Create_Valid_Node()
    {
        var zoneId = Guid.NewGuid();
        var coordinate = new GeoCoordinate(-32.94, -60.63);

        var node = new PedestrianNode(zoneId, coordinate);

        Assert.NotEqual(Guid.Empty, node.Id);
        Assert.Equal(zoneId, node.ZoneId);
        Assert.Equal(coordinate, node.Coordinate);
    }

    [Fact]
    public void Should_Reject_Empty_Zone()
    {
        Assert.Throws<ArgumentException>(() =>
            new PedestrianNode(
                Guid.Empty,
                new GeoCoordinate(0, 0)));
    }

    [Fact]
    public void Should_Reject_Null_Coordinate()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new PedestrianNode(Guid.NewGuid(), null!));
    }
}
