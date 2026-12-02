using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Domain.Tests.ValueObjects;

public sealed class AccessibilityIndicatorTests
{
    [Theory]
    [InlineData(10, 10, 100)]
    [InlineData(10, 8, 80)]
    [InlineData(10, 5, 50)]
    [InlineData(10, 0, 0)]
    [InlineData(3, 2, 66.67)]
    public void Should_Calculate_Ari(
        int baseline,
        int retained,
        double expected)
    {
        var indicator = new AccessibilityIndicator(
            baseline, retained);

        Assert.Equal(expected, indicator.Ari);
        Assert.Equal(baseline - retained, indicator.LostPairs);
    }

    [Fact]
    public void Should_Return_Null_Without_Baseline()
    {
        var indicator = new AccessibilityIndicator(0, 0);

        Assert.Null(indicator.Ari);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(5, -1)]
    [InlineData(5, 6)]
    public void Should_Reject_Invalid_Counts(
        int baseline,
        int retained)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AccessibilityIndicator(baseline, retained));
    }
}
