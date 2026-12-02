using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Application.Common;
using BlindSpot.Application.Features.Scenarios.DTOs;
using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using FluentValidation;
using MediatR;

namespace BlindSpot.Application.Features.Scenarios.Commands;

public sealed record CreateScenarioCommand(
    CreateScenarioRequest Data)
    : IRequest<Result<ScenarioDto>>;

public sealed class CreateScenarioCommandValidator
    : AbstractValidator<CreateScenarioCommand>
{
    public CreateScenarioCommandValidator()
    {
        RuleFor(x => x.Data)
            .NotNull();

        When(x => x.Data is not null, () =>
        {
            RuleFor(x => x.Data.ZoneId)
                .NotEmpty();

            RuleFor(x => x.Data.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Data.EndDate)
                .GreaterThan(x => x.Data.StartDate);

            RuleFor(x => x.Data)
                .Must(data =>
                    data.EndDate.DayNumber -
                    data.StartDate.DayNumber <= 90)
                .WithMessage(
                    "Maximum scenario horizon is 90 days.");

            RuleFor(x => x.Data.Interventions)
                .NotEmpty()
                .Must(items =>
                    items is not null && items.Length <= 20)
                .WithMessage(
                    "A maximum of 20 interventions is allowed.");

            RuleForEach(x => x.Data.Interventions)
                .NotNull()
                .SetValidator(new InterventionRequestValidator());
        });
    }
}

public sealed class InterventionRequestValidator
    : AbstractValidator<InterventionRequest>
{
    public InterventionRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(value =>
                Enum.TryParse<InterventionType>(
                    value, false, out var type) &&
                Enum.IsDefined(type) &&
                type.ToString() == value)
            .WithMessage("Invalid intervention type.");

        RuleFor(x => x.DurationDays)
            .InclusiveBetween(1, 90);

        RuleFor(x => x.BlockedSegmentIds)
            .NotEmpty()
            .Must(ids => ids is not null && ids.Length <= 200);

        RuleForEach(x => x.BlockedSegmentIds)
            .NotEmpty();
    }
}

public sealed class CreateScenarioCommandHandler
    : IRequestHandler<CreateScenarioCommand, Result<ScenarioDto>>
{
    private readonly IUrbanNetworkRepository _networkRepository;

    private readonly IScenarioRepository _scenarioRepository;

    public CreateScenarioCommandHandler(
        IUrbanNetworkRepository networkRepository,
        IScenarioRepository scenarioRepository)
    {
        _networkRepository = networkRepository;
        _scenarioRepository = scenarioRepository;
    }

    public async Task<Result<ScenarioDto>> Handle(
        CreateScenarioCommand request,
        CancellationToken cancellationToken)
    {
        var data = request.Data;

        var network = await _networkRepository.GetNetworkAsync(
            data.ZoneId,
            cancellationToken);

        if (network is null)
        {
            return Result<ScenarioDto>.Failure(
                new Error(
                    "ZONE_NOT_FOUND",
                    "Urban zone does not exist."));
        }

        var validSegments = network.Segments
            .Select(segment => segment.Id)
            .ToHashSet();

        var scenario = new Scenario(
            data.ZoneId,
            data.Name,
            data.StartDate,
            data.EndDate);

        foreach (var work in data.Interventions)
        {
            if (work.BlockedSegmentIds
                .Any(id => !validSegments.Contains(id)))
            {
                return Result<ScenarioDto>.Failure(
                    new Error(
                        "INVALID_SEGMENT",
                        "A blocked segment does not belong to the zone."));
            }

            if (work.StartDate < data.StartDate ||
                work.StartDate >= data.EndDate ||
                work.DurationDays >
                    data.EndDate.DayNumber -
                    work.StartDate.DayNumber)
            {
                return Result<ScenarioDto>.Failure(
                    new Error(
                        "INVALID_INTERVENTION_DATES",
                        "Intervention falls outside the scenario horizon."));
            }

            var intervention = new UrbanIntervention(
                scenario.Id,
                work.Name,
                Enum.Parse<InterventionType>(work.Type),
                work.StartDate,
                work.DurationDays,
                work.BlockedSegmentIds);

            scenario.AddIntervention(intervention);
        }

        await _scenarioRepository.AddAsync(
            scenario,
            cancellationToken);

        return Result<ScenarioDto>.Success(
            ScenarioDto.FromDomain(scenario));
    }
}
