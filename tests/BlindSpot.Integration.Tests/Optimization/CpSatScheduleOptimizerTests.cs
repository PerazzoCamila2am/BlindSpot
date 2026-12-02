using BlindSpot.Application.Abstractions.Optimization;
using BlindSpot.Infrastructure.Optimization;
using Xunit;

namespace BlindSpot.Integration.Tests.Optimization;

public sealed class CpSatScheduleOptimizerTests
{
    [Fact]
    public void Should_Avoid_Harmful_Overlap()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        var problem = new ScheduleOptimizationProblem(
            7,
            new[]
            {
                new OptimizationWork(first, 0, 3),
                new OptimizationWork(second, 0, 2)
            },
            new[] { 0, 0, 0, 10 },
            10);

        var result =
            new CpSatScheduleOptimizer().Optimize(problem);

        Assert.True(result.IsFeasible);
        Assert.True(result.IsOptimal);
        Assert.Equal(0L, result.ObjectiveValue);

        var startA = result.Works
            .Single(x => x.InterventionId == first)
            .StartOffset;

        var startB = result.Works
            .Single(x => x.InterventionId == second)
            .StartOffset;

        Assert.True(
            startA + 3 <= startB ||
            startB + 2 <= startA);
    }

    [Fact]
    public void Should_Allow_Harmless_Overlap()
    {
        var problem = new ScheduleOptimizationProblem(
            3,
            new[]
            {
                new OptimizationWork(Guid.NewGuid(), 0, 3),
                new OptimizationWork(Guid.NewGuid(), 0, 3)
            },
            new[] { 0, 0, 0, 0 },
            10);

        var result =
            new CpSatScheduleOptimizer().Optimize(problem);

        Assert.True(result.IsFeasible);
        Assert.Equal(0L, result.ObjectiveValue);
        Assert.All(result.Works,
            work => Assert.Equal(0, work.StartOffset));
    }

    [Fact]
    public void Should_Minimize_Unavoidable_Loss()
    {
        var problem = new ScheduleOptimizationProblem(
            4,
            new[]
            {
                new OptimizationWork(Guid.NewGuid(), 0, 3),
                new OptimizationWork(Guid.NewGuid(), 0, 3)
            },
            new[] { 0, 0, 0, 10 },
            10);

        var result =
            new CpSatScheduleOptimizer().Optimize(problem);

        Assert.True(result.IsFeasible);
        Assert.True(result.IsOptimal);
        Assert.Equal(20L, result.ObjectiveValue);
    }

    [Fact]
    public void Should_Reject_Invalid_Cost_Table()
    {
        var problem = new ScheduleOptimizationProblem(
            7,
            new[]
            {
                new OptimizationWork(Guid.NewGuid(), 0, 3)
            },
            new[] { 0 },
            10);

        Assert.Throws<ArgumentException>(() =>
            new CpSatScheduleOptimizer().Optimize(problem));
    }

    [Fact]
    public void Should_Preserve_All_Works_Within_Horizon()
    {
        var works = new[]
        {
            new OptimizationWork(Guid.NewGuid(), 0, 3),
            new OptimizationWork(Guid.NewGuid(), 1, 2)
        };

        var problem = new ScheduleOptimizationProblem(
            7,
            works,
            new[] { 0, 2, 3, 20 },
            10);

        var result =
            new CpSatScheduleOptimizer().Optimize(problem);

        Assert.True(result.IsFeasible);
        Assert.Equal(works.Length, result.Works.Count);

        foreach (var work in works)
        {
            var optimized = result.Works.Single(
                x => x.InterventionId == work.InterventionId);

            Assert.InRange(
                optimized.StartOffset,
                0,
                problem.HorizonDays - work.DurationDays);
        }
    }
}
