using BlindSpot.Infrastructure.Geospatial;
using Xunit;

namespace BlindSpot.Integration.Tests.Geospatial;

public sealed class GeographicDistanceTests
{
    [Fact]
    public void SameCoordinateHasZeroDistance()
    {
        var distance = GeographicDistance.Calculate(
            -32.9468, -60.6393,
            -32.9468, -60.6393);

        Assert.Equal(0, distance);
    }

    [Fact]
    public void DistanceIsSymmetric()
    {
        var forward = GeographicDistance.Calculate(
            -32.9468, -60.6393,
            -32.9477, -60.6382);

        var backward = GeographicDistance.Calculate(
            -32.9477, -60.6382,
            -32.9468, -60.6393);

        Assert.Equal(forward, backward, 6);
    }

    [Fact]
    public void OneDegreeAtEquatorHasExpectedDistance()
    {
        var distance = GeographicDistance.Calculate(
            0, 0, 0, 1);

        Assert.InRange(distance, 111000, 112000);
    }

    [Fact]
    public void NearbyRosarioCoordinatesHaveReasonableDistance()
    {
        var distance = GeographicDistance.Calculate(
            -32.9468, -60.6393,
            -32.9477, -60.6393);

        Assert.InRange(distance, 99, 102);
    }
}
