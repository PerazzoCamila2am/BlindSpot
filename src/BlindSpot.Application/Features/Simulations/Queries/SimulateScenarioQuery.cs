using BlindSpot.Domain.Enums;
using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Application.Common;
using BlindSpot.Application.Features.Simulations.DTOs;
using BlindSpot.Domain.Services;
using BlindSpot.Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace BlindSpot.Application.Features.Simulations.Queries;

public sealed record SimulateScenarioQuery(
    Guid ScenarioId,
    SimulationRequest Data)
    : IRequest<Result<ScenarioSimulationResult>>;

public sealed class SimulateScenarioQueryValidator
    : AbstractValidator<SimulateScenarioQuery>
{
    public SimulateScenarioQueryValidator()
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
        });
    }
}

public sealed class SimulateScenarioQueryHandler
    : IRequestHandler<
        SimulateScenarioQuery,
        Result<ScenarioSimulationResult>>
{
    private readonly IScenarioRepository _scenarioRepository;

    private readonly IUrbanNetworkRepository _networkRepository;

    private readonly AccessibilitySimulationEngine _engine = new();

    public SimulateScenarioQueryHandler(
        IScenarioRepository scenarioRepository,
        IUrbanNetworkRepository networkRepository)
    {
        _scenarioRepository = scenarioRepository;
        _networkRepository = networkRepository;
    }

    public async Task<Result<ScenarioSimulationResult>> Handle(
        SimulateScenarioQuery request,
        CancellationToken cancellationToken)
    {
        var scenario = await _scenarioRepository.GetByIdAsync(
            request.ScenarioId,
            cancellationToken);

        if (scenario is null)
        {
            return Result<ScenarioSimulationResult>.Failure(
                new Error(
                    "SCENARIO_NOT_FOUND",
                    "Scenario does not exist."));
        }

        var network = await _networkRepository.GetNetworkAsync(
            scenario.ZoneId,
            cancellationToken);

        if (network is null)
        {
            return Result<ScenarioSimulationResult>.Failure(
                new Error(
                    "ZONE_NOT_FOUND",
                    "Urban zone does not exist."));
        }

        var availableProfiles =
            await _networkRepository.GetProfilesAsync(
                cancellationToken);

        var selectedProfiles = availableProfiles
            .Where(profile =>
                request.Data.ProfileIds.Contains(profile.Id))
            .ToArray();

        if (selectedProfiles.Length !=
            request.Data.ProfileIds.Length)
        {
            return Result<ScenarioSimulationResult>.Failure(
                new Error(
                    "INVALID_PROFILE",
                    "One or more profiles do not exist."));
        }

        var validOrigins = network.Nodes
            .Select(node => node.Id)
            .ToHashSet();

        if (request.Data.OriginNodeIds
            .Any(id => !validOrigins.Contains(id)))
        {
            return Result<ScenarioSimulationResult>.Failure(
                new Error(
                    "INVALID_ORIGIN",
                    "An origin node does not belong to the zone."));
        }

        var validSegments = network.Segments
            .Select(segment => segment.Id)
            .ToHashSet();

        if (scenario.Interventions
            .SelectMany(work => work.BlockedSegmentIds)
            .Any(id => !validSegments.Contains(id)))
        {
            return Result<ScenarioSimulationResult>.Failure(
                new Error(
                    "INVALID_SEGMENT",
                    "The scenario references unavailable segments."));
        }

        var result = _engine.Simulate(
            network,
            scenario,
            selectedProfiles,
            request.Data.OriginNodeIds,
            cancellationToken,
            Enum.Parse<AnalysisMode>(request.Data.AnalysisMode));

        return Result<ScenarioSimulationResult>.Success(result);
    }
}

