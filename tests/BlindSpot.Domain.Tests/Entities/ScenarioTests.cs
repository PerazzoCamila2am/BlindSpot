using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using Xunit;

namespace BlindSpot.Domain.Tests.Entities;

public sealed class ScenarioTests
{
    private readonly DateOnly _start = new(2027, 1, 1);

    private Scenario CreateScenario()
    {
        return new Scenario(
            Guid.NewGuid(),
            "Test scenario",
            _start,
            _start.AddDays(10));
    }

    private UrbanIntervention CreateIntervention(
        Scenario scenario,
        Guid segmentId,
        int offset = 0,
        int duration = 3)
    {
        return new UrbanIntervention(
            scenario.Id,
            "Test work",
            InterventionType.SidewalkRepair,
            _start.AddDays(offset),
            duration,
            new[] { segmentId });
    }

    [Fact]
    public void Should_Create_Scenario()
    {
        var scenario = CreateScenario();

        Assert.NotEqual(Guid.Empty, scenario.Id);
        Assert.Empty(scenario.Interventions);
    }

    [Fact]
    public void Should_Reject_Invalid_Date_Range()
    {
        Assert.Throws<ArgumentException>(() =>
            new Scenario(
                Guid.NewGuid(),
                "Invalid",
                _start,
                _start));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Should_Reject_Invalid_Duration(int duration)
    {
        var scenario = CreateScenario();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CreateIntervention(
                scenario, Guid.NewGuid(), 0, duration));
    }

    [Fact]
    public void Should_Respect_Exclusive_End_Date()
    {
        var scenario = CreateScenario();

        var work = CreateIntervention(
            scenario, Guid.NewGuid());

        Assert.True(work.IsActiveOn(_start));
        Assert.True(work.IsActiveOn(_start.AddDays(2)));
        Assert.False(work.IsActiveOn(_start.AddDays(3)));
    }

    [Fact]
    public void Should_Reject_Work_Outside_Horizon()
    {
        var scenario = CreateScenario();

        var work = CreateIntervention(
            scenario, Guid.NewGuid(), 9, 3);

        Assert.Throws<InvalidOperationException>(
            () => scenario.AddIntervention(work));
    }

    [Fact]
    public void Should_Reject_Work_From_Another_Scenario()
    {
        var scenario = CreateScenario();
        var other = CreateScenario();

        var work = CreateIntervention(
            other, Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(
            () => scenario.AddIntervention(work));
    }

    [Fact]
    public void Should_Combine_Simultaneous_Closures()
    {
        var scenario = CreateScenario();

        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        scenario.AddIntervention(
            CreateIntervention(scenario, first));

        scenario.AddIntervention(
            CreateIntervention(scenario, second, 1));

        var blocked = scenario.GetBlockedSegments(
            _start.AddDays(1));

        Assert.Equal(2, blocked.Count);
        Assert.Contains(first, blocked);
        Assert.Contains(second, blocked);
    }

    [Fact]
    public void Should_Not_Duplicate_Blocked_Segments()
    {
        var scenario = CreateScenario();
        var segmentId = Guid.NewGuid();

        scenario.AddIntervention(
            CreateIntervention(scenario, segmentId));

        scenario.AddIntervention(
            CreateIntervention(scenario, segmentId, 1));

        Assert.Single(
            scenario.GetBlockedSegments(_start.AddDays(1)));
    }
}
