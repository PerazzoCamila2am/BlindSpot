using BlindSpot.Domain.Enums;
using BlindSpot.Application.Abstractions.Optimization;
using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Application.Common;
using BlindSpot.Application.Features.Optimizations.DTOs;
using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Services;
using FluentValidation;
using MediatR;

namespace BlindSpot.Application.Features.Optimizations.Queries;

public sealed record OptimizeScenarioQuery(
    Guid ScenarioId,
    OptimizationRequest Data)
    : IRequest<Result<OptimizationResponse>>;

public sealed class OptimizeScenarioQueryValidator
    : AbstractValidator<OptimizeScenarioQuery>
{
    public OptimizeScenarioQueryValidator()
    {
        RuleFor(x => x.ScenarioId).NotEmpty();

        RuleFor(x => x.Data).NotNull();

        When(x => x.Data is not null, () =>
        {
            RuleFor(x => x.Data.AnalysisMode)
                .Must(mode => mode is "Verified" or "Exploratory")
                .WithMessage("Invalid analysis mode.");

            RuleFor(x => x.Data.ProfileIds)
                .NotEmpty()
                .Must(ids =>
                    ids is not null &&
                    ids.Length <= 3 &&
                    ids.Distinct().Count() == ids.Length);

            RuleForEach(x => x.Data.ProfileIds)
                .NotEmpty();

            RuleFor(x => x.Data.OriginNodeIds)
                .NotEmpty()
                .Must(ids =>
                    ids is not null &&
                    ids.Length <= 50 &&
                    ids.Distinct().Count() == ids.Length);

            RuleForEach(x => x.Data.OriginNodeIds)
                .NotEmpty();

            RuleFor(x => x.Data.TimeLimitSeconds)
                .InclusiveBetween(1, 30);
        });
    }
}

public sealed class OptimizeScenarioQueryHandler
    : IRequestHandler<
        OptimizeScenarioQuery,
        Result<OptimizationResponse>>
{
    private readonly IScenarioRepository _scenarios;

    private readonly IUrbanNetworkRepository _networks;

    private readonly IScheduleOptimizer _optimizer;

    public OptimizeScenarioQueryHandler(
        IScenarioRepository scenarios,
        IUrbanNetworkRepository networks,
        IScheduleOptimizer optimizer)
    {
        _scenarios = scenarios;
        _networks = networks;
        _optimizer = optimizer;
    }

    public async Task<Result<OptimizationResponse>> Handle(
        OptimizeScenarioQuery request,
        CancellationToken cancellationToken)
    {
        var scenario = await _scenarios.GetByIdAsync(
            request.ScenarioId,
            cancellationToken);

        if (scenario is null)
        {
            return Fail(
                "SCENARIO_NOT_FOUND",
                "Scenario does not exist.");
        }

        var works = scenario.Interventions
            .OrderBy(work => work.Id)
            .ToArray();

        if (works.Length is < 1 or > 8)
        {
            return Fail(
                "OPTIMIZATION_LIMIT",
                "Optimization supports between 1 and 8 interventions.");
        }

        var network = await _networks.GetNetworkAsync(
            scenario.ZoneId,
            cancellationToken);

        if (network is null)
        {
            return Fail(
                "ZONE_NOT_FOUND",
                "Urban zone does not exist.");
        }

        var horizon = scenario.EndDate.DayNumber -
                      scenario.StartDate.DayNumber;

        if (horizon is < 1 or > 90)
        {
            return Fail(
                "INVALID_HORIZON",
                "Optimization supports up to 90 days.");
        }

        var profiles = await _networks.GetProfilesAsync(
            cancellationToken);

        var selectedProfiles = profiles.Where(profile =>
            request.Data.ProfileIds.Contains(profile.Id))
            .ToArray();

        if (selectedProfiles.Length !=
            request.Data.ProfileIds.Length)
        {
            return Fail(
                "INVALID_PROFILE",
                "One or more mobility profiles do not exist.");
        }

        var validNodes = network.Nodes
            .Select(node => node.Id)
            .ToHashSet();

        if (request.Data.OriginNodeIds.Any(
            id => !validNodes.Contains(id)))
        {
            return Fail(
                "INVALID_ORIGIN",
                "An origin does not belong to the zone.");
        }

        var validSegments = network.Segments
            .Select(segment => segment.Id)
            .ToHashSet();

        if (works.SelectMany(work => work.BlockedSegmentIds)
            .Any(id => !validSegments.Contains(id)))
        {
            return Fail(
                "INVALID_SEGMENT",
                "A blocked segment does not exist.");
        }

        long estimatedRoutes =
            ((1L << works.Length) + horizon * 2L + 2L) *
            selectedProfiles.Length *
            request.Data.OriginNodeIds.Length *
            network.Destinations.Count;

        if (estimatedRoutes > 100000)
        {
            return Fail(
                "OPTIMIZATION_COMPLEXITY_LIMIT",
                "The selected optimization problem is too large.");
        }

        var engine = new AccessibilitySimulationEngine();

        var originalSimulation = engine.Simulate(
            network,
            scenario,
            selectedProfiles,
            request.Data.OriginNodeIds,
            cancellationToken,
            Enum.Parse<AnalysisMode>(request.Data.AnalysisMode));

        var originalMetrics =
            OptimizationCostCalculator.CalculateMetrics(
                originalSimulation);

        var costs =
            OptimizationCostCalculator.CalculateCombinationCosts(
                network,
                scenario,
                works,
                selectedProfiles,
                request.Data.OriginNodeIds,
            cancellationToken,
            Enum.Parse<AnalysisMode>(request.Data.AnalysisMode));

        var problem = new ScheduleOptimizationProblem(
            horizon,
            works.Select(work => new OptimizationWork(
                work.Id,
                work.StartDate.DayNumber -
                    scenario.StartDate.DayNumber,
                work.DurationDays))
                .ToArray(),
            costs,
            request.Data.TimeLimitSeconds);

        var solution = _optimizer.Optimize(
            problem,
            cancellationToken);

        if (!solution.IsFeasible)
        {
            return Result<OptimizationResponse>.Success(
                new OptimizationResponse(
                    scenario.Id,
                    solution.Status,
                    false,
                    false,
                    null,
                    originalMetrics,
                    null,
                    Array.Empty<OptimizedInterventionDto>(),
                    originalSimulation,
                    null));
        }

        var alternative = new Scenario(
            scenario.ZoneId,
            scenario.Name + " - Optimized",
            scenario.StartDate,
            scenario.EndDate);

        var changes = new List<OptimizedInterventionDto>();

        foreach (var work in works)
        {
            var optimized = solution.Works.Single(
                item => item.InterventionId == work.Id);

            var newStart = scenario.StartDate.AddDays(
                optimized.StartOffset);

            alternative.AddIntervention(
                new UrbanIntervention(
                    alternative.Id,
                    work.Name,
                    work.Type,
                    newStart,
                    work.DurationDays,
                    work.BlockedSegmentIds));

            changes.Add(new OptimizedInterventionDto(
                work.Id,
                work.Name,
                work.StartDate,
                newStart,
                newStart.AddDays(work.DurationDays),
                work.DurationDays,
                work.BlockedSegmentIds.ToArray()));
        }

        var optimizedSimulation = engine.Simulate(
            network,
            alternative,
            selectedProfiles,
            request.Data.OriginNodeIds,
            cancellationToken,
            Enum.Parse<AnalysisMode>(request.Data.AnalysisMode));

        var optimizedMetrics =
            OptimizationCostCalculator.CalculateMetrics(
                optimizedSimulation);

        if (optimizedMetrics.WeightedCost >
            originalMetrics.WeightedCost ||
            optimizedMetrics.WeightedCost != solution.ObjectiveValue)
        {
            throw new InvalidOperationException(
                "Optimization results failed verification.");
        }

        double? improvement =
            originalMetrics.WeightedCost == 0
                ? null
                : Math.Round(
                    (originalMetrics.WeightedCost -
                     optimizedMetrics.WeightedCost) *
                    100.0 / originalMetrics.WeightedCost,
                    2);

        return Result<OptimizationResponse>.Success(
            new OptimizationResponse(
                scenario.Id,
                solution.Status,
                true,
                solution.IsOptimal,
                improvement,
                originalMetrics,
                optimizedMetrics,
                changes.AsReadOnly(),
                originalSimulation,
                optimizedSimulation));
    }

    private static Result<OptimizationResponse> Fail(
        string code,
        string message)
    {
        return Result<OptimizationResponse>.Failure(
            new Error(code, message));
    }
}

