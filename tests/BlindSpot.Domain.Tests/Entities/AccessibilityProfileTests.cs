using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using Xunit;

namespace BlindSpot.Domain.Tests.Entities;

public sealed class AccessibilityProfileTests
{
    [Fact]
    public void Should_Create_Valid_Profile()
    {
        var profile = new AccessibilityProfile(
            "Wheelchair",
            MobilityType.Wheelchair,
            minimumWidthMeters: 1.2,
            maximumSlopePercentage: 8,
            maximumSteps: 0,
            requiresCurbRamp: true,
            requiresStableSurface: true);

        Assert.NotEqual(Guid.Empty, profile.Id);
        Assert.Equal("Wheelchair", profile.Name);
        Assert.Equal(MobilityType.Wheelchair, profile.Type);
        Assert.Equal(1.2, profile.MinimumWidthMeters);
        Assert.Equal(8, profile.MaximumSlopePercentage);
        Assert.Equal(0, profile.MaximumSteps);
        Assert.True(profile.RequiresCurbRamp);
        Assert.True(profile.RequiresStableSurface);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Should_Reject_Invalid_Name(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new AccessibilityProfile(
                name!,
                MobilityType.Wheelchair));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Should_Reject_Invalid_Minimum_Width(double width)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AccessibilityProfile(
                "Profile",
                MobilityType.Wheelchair,
                minimumWidthMeters: width));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Should_Reject_Invalid_Slope(double slope)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AccessibilityProfile(
                "Profile",
                MobilityType.Wheelchair,
                maximumSlopePercentage: slope));
    }

    [Fact]
    public void Should_Reject_Negative_Maximum_Steps()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AccessibilityProfile(
                "Profile",
                MobilityType.Wheelchair,
                maximumSteps: -1));
    }

    [Fact]
    public void Should_Reject_Invalid_Mobility_Type()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AccessibilityProfile(
                "Profile",
                (MobilityType)999));
    }

    [Fact]
    public void Should_Allow_Unrestricted_Parameters()
    {
        var profile = new AccessibilityProfile(
            "Pedestrian",
            MobilityType.StandardPedestrian);

        Assert.Null(profile.MinimumWidthMeters);
        Assert.Null(profile.MaximumSlopePercentage);
        Assert.Null(profile.MaximumSteps);
    }
}
