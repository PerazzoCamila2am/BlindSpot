using BlindSpot.Infrastructure.Geospatial;
using Xunit;

namespace BlindSpot.Integration.Tests.Geospatial;

public sealed class OsmAccessibilityMapperTests
{
    [Fact]
    public void MissingAttributesRemainUnknown()
    {
        var result = OsmAccessibilityMapper.Map(
            new Dictionary<string, string>());

        Assert.Null(result.WidthMeters);
        Assert.Null(result.SlopePercentage);
        Assert.Null(result.StepCount);
        Assert.Null(result.HasObstacle);
        Assert.Null(result.HasCurbRamp);
        Assert.Null(result.IsSurfaceStable);
    }

    [Fact]
    public void ShouldParseKnownMeasurements()
    {
        var result = OsmAccessibilityMapper.Map(
            new Dictionary<string, string>
            {
                ["width"] = "1.5 m",
                ["incline"] = "-6%",
                ["step_count"] = "2",
                ["surface"] = "asphalt"
            });

        Assert.Equal(1.5, result.WidthMeters);
        Assert.Equal(6, result.SlopePercentage);
        Assert.Equal(2, result.StepCount);
        Assert.True(result.IsSurfaceStable);
    }

    [Fact]
    public void InvalidMeasurementsRemainUnknown()
    {
        var result = OsmAccessibilityMapper.Map(
            new Dictionary<string, string>
            {
                ["width"] = "-1",
                ["incline"] = "up",
                ["step_count"] = "-2",
                ["surface"] = "unknown"
            });

        Assert.Null(result.WidthMeters);
        Assert.Null(result.SlopePercentage);
        Assert.Null(result.StepCount);
        Assert.Null(result.IsSurfaceStable);
    }

    [Theory]
    [InlineData("sand")]
    [InlineData("mud")]
    public void ShouldRecognizePotentiallyUnstableSurface(
        string surface)
    {
        var result = OsmAccessibilityMapper.Map(
            new Dictionary<string, string>
            {
                ["surface"] = surface
            });

        Assert.False(result.IsSurfaceStable);
    }
}
