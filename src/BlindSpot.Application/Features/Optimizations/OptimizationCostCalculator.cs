using BlindSpot.Domain.Enums;
using BlindSpot.Application.Features.Optimizations.DTOs;
using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Services;
using BlindSpot.Domain.ValueObjects;

namespace BlindSpot.Application.Features.Optimizations;

public static class OptimizationCostCalculator
{
    public static OptimizationMetrics CalculateMetrics(
        ScenarioSimulationResult simulation)
    {
        long lost = simulation.Days.Sum(
            day => (long)day.Indicator.LostPairs);

        long essential = simulation.Days.Sum(
            day => (long)day.EssentialDestinationIndicator.LostPairs);

        return new OptimizationMetrics(
            lost,
            essential,
            lost + essential * 2);
    }

    public static int[] CalculateCombinationCosts(
        PedestrianNetwork network,
        Scenario original,
        IReadOnlyList<UrbanIntervention> works,
        IReadOnlyCollection<AccessibilityProfile> profiles,
        IReadOnlyCollection<Guid> origins,
        CancellationToken cancellationToken,
        AnalysisMode analysisMode = AnalysisMode.Verified)
    {
        if (works.Count is < 1 or > 8)
        {
            throw new ArgumentException(
                "Between 1 and 8 works are required.");
        }

        var costs = new int[1 << works.Count];

        var engine = new AccessibilitySimulationEngine();

        for (int mask = 0; mask < costs.Length; mask++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var temporary = new Scenario(
                original.ZoneId,
                "Combination evaluation",
                original.StartDate,
                original.StartDate.AddDays(1));

            for (int index = 0; index < works.Count; index++)
            {
                if ((mask & (1 << index)) == 0)
                {
                    continue;
                }

                var work = works[index];

                temporary.AddIntervention(
                    new UrbanIntervention(
                        temporary.Id,
                        work.Name,
                        work.Type,
                        temporary.StartDate,
                        1,
                        work.BlockedSegmentIds));
            }

            var simulation = engine.Simulate(
                network,
                temporary,
                profiles,
                origins,
                cancellationToken,
                analysisMode);

            costs[mask] = checked(
                (int)CalculateMetrics(simulation).WeightedCost);
        }

        return costs;
    }
}

