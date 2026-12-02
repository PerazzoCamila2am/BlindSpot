using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Domain.Tests.ValueObjects;

public sealed class GeoCoordinateTests
{
    [Fact]
    public void Should_Create_Valid_Coordinate()
    {
        var coordinate = new GeoCoordinate(
            -32.9468,
            -60.6393);

        Assert.Equal(-32.9468, coordinate.Latitude);
        Assert.Equal(-60.6393, coordinate.Longitude);
    }

    [Theory]
    [InlineData(-91)]
    [InlineData(91)]
    [InlineData(150)]
    public void Should_Reject_Invalid_Latitude(double latitude)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GeoCoordinate(latitude, 0));
    }

    [Theory]
    [InlineData(-181)]
    [InlineData(181)]
    [InlineData(300)]
    public void Should_Reject_Invalid_Longitude(double longitude)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GeoCoordinate(0, longitude));
    }

    [Theory]
    [InlineData(-90, -180)]
    [InlineData(90, 180)]
    [InlineData(0, 0)]
    public void Should_Accept_Boundary_Coordinates(
        double latitude,
        double longitude)
    {
        var coordinate = new GeoCoordinate(latitude, longitude);

        Assert.Equal(latitude, coordinate.Latitude);
        Assert.Equal(longitude, coordinate.Longitude);
    }

    [Fact]
    public void Coordinates_With_Same_Values_Should_Be_Equal()
    {
        var first = new GeoCoordinate(-32.9468, -60.6393);
        var second = new GeoCoordinate(-32.9468, -60.6393);

        Assert.Equal(first, second);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Should_Reject_Non_Finite_Values(double value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GeoCoordinate(value, 0));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GeoCoordinate(0, value));
    }
}
