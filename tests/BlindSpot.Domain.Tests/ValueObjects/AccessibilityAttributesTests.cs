using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Domain.Tests.ValueObjects;

public sealed class AccessibilityAttributesTests
{
    [Fact]
    public void Should_Create_Valid_Accessibility_Attributes()
    {
        var attributes = new AccessibilityAttributes(
            widthMeters: 1.8,
            slopePercentage: 4,
            stepCount: 0,
            hasObstacle: false,
            hasCurbRamp: true,
            isSurfaceStable: true);

        Assert.Equal(1.8, attributes.WidthMeters);
        Assert.Equal(4, attributes.SlopePercentage);
        Assert.Equal(0, attributes.StepCount);
        Assert.False(attributes.HasObstacle);
        Assert.True(attributes.HasCurbRamp);
        Assert.True(attributes.IsSurfaceStable);
    }

    [Fact]
    public void Should_Allow_Unknown_Attributes()
    {
        var attributes = new AccessibilityAttributes();

        Assert.Null(attributes.WidthMeters);
        Assert.Null(attributes.SlopePercentage);
        Assert.Null(attributes.StepCount);
        Assert.Null(attributes.HasObstacle);
        Assert.Null(attributes.HasCurbRamp);
        Assert.Null(attributes.IsSurfaceStable);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Should_Reject_Invalid_Width(double width)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new AccessibilityAttributes(widthMeters: width));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Should_Reject_Negative_Slope(double slope)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new AccessibilityAttributes(
                slopePercentage: slope));
    }

    [Fact]
    public void Should_Reject_Negative_Step_Count()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new AccessibilityAttributes(stepCount: -1));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Should_Reject_Non_Finite_Measurements(double value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new AccessibilityAttributes(widthMeters: value));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new AccessibilityAttributes(
                slopePercentage: value));
    }

    [Fact]
    public void Attributes_With_Same_Values_Should_Be_Equal()
    {
        var first = new AccessibilityAttributes(
            widthMeters: 1.5,
            stepCount: 0);

        var second = new AccessibilityAttributes(
            widthMeters: 1.5,
            stepCount: 0);

        Assert.Equal(first, second);
    }
}
