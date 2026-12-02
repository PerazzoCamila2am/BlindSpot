using BlindSpot.Domain.Entities;

namespace BlindSpot.Application.Features.Scenarios.DTOs;

public sealed record InterventionRequest(
    string Name,
    string Type,
    DateOnly StartDate,
    int DurationDays,
    Guid[] BlockedSegmentIds);

public sealed record CreateScenarioRequest(
    Guid ZoneId,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    InterventionRequest[] Interventions);

public sealed record InterventionDto(
    Guid Id,
    string Name,
    string Type,
    DateOnly StartDate,
    DateOnly EndDate,
    int DurationDays,
    IReadOnlyList<Guid> BlockedSegmentIds);

public sealed record ScenarioDto(
    Guid Id,
    Guid ZoneId,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    IReadOnlyList<InterventionDto> Interventions)
{
    public static ScenarioDto FromDomain(Scenario scenario)
    {
        return new ScenarioDto(
            scenario.Id,
            scenario.ZoneId,
            scenario.Name,
            scenario.StartDate,
            scenario.EndDate,
            scenario.Interventions
                .Select(work => new InterventionDto(
                    work.Id,
                    work.Name,
                    work.Type.ToString(),
                    work.StartDate,
                    work.EndDate,
                    work.DurationDays,
                    work.BlockedSegmentIds.ToArray()))
                .ToArray());
    }
}
