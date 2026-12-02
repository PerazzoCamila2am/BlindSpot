using BlindSpot.Infrastructure.Optimization;
using Xunit;

namespace BlindSpot.Integration.Tests.Optimization;

public sealed class OrToolsProofOfConceptTests
{
    [Fact]
    public void Solver_Should_Schedule_Both_Works_Without_Overlap()
    {
        // Arrange
        var optimizer = new OrToolsProofOfConcept();

        // Act
        var result = optimizer.Solve();

        // Assert
        Assert.True(result.IsFeasible);

        Assert.Equal(3L, result.EndA - result.StartA);
        Assert.Equal(2L, result.EndB - result.StartB);

        bool noOverlap =
            result.EndA <= result.StartB ||
            result.EndB <= result.StartA;

        Assert.True(noOverlap);

        Assert.InRange(result.StartA, 0L, 7L);
        Assert.InRange(result.StartB, 0L, 7L);

        Assert.InRange(result.EndA, 0L, 7L);
        Assert.InRange(result.EndB, 0L, 7L);

        Assert.Equal(
            5L,
            Math.Max(result.EndA, result.EndB));
    }

    [Theory]
    [InlineData(4)]
    [InlineData(3)]
    [InlineData(2)]
    [InlineData(1)]
    public void Solver_Should_Report_Infeasible_When_Horizon_Is_Too_Short(
        int horizon)
    {
        // Arrange
        var optimizer = new OrToolsProofOfConcept();

        // Act
        var result = optimizer.Solve(horizon);

        // Assert
        Assert.False(result.IsFeasible);
        Assert.Equal("Infeasible", result.Status);
    }

    [Fact]
    public void Solver_Should_Find_Optimal_Solution_With_Minimum_Horizon()
    {
        // Arrange
        var optimizer = new OrToolsProofOfConcept();

        // Act
        var result = optimizer.Solve(5);

        // Assert
        Assert.True(result.IsFeasible);
        Assert.Equal("Optimal", result.Status);

        Assert.Equal(
            5L,
            Math.Max(result.EndA, result.EndB));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Solver_Should_Reject_Invalid_Horizon(int horizon)
    {
        // Arrange
        var optimizer = new OrToolsProofOfConcept();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => optimizer.Solve(horizon));
    }
}
