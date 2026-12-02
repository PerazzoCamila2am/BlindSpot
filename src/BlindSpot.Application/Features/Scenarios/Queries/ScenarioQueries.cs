using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Application.Common;
using BlindSpot.Application.Features.Scenarios.DTOs;
using FluentValidation;
using MediatR;

namespace BlindSpot.Application.Features.Scenarios.Queries;

public sealed record GetScenariosQuery
    : IRequest<IReadOnlyList<ScenarioDto>>;

public sealed class GetScenariosQueryHandler
    : IRequestHandler<GetScenariosQuery, IReadOnlyList<ScenarioDto>>
{
    private readonly IScenarioRepository _repository;

    public GetScenariosQueryHandler(
        IScenarioRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ScenarioDto>> Handle(
        GetScenariosQuery request,
        CancellationToken cancellationToken)
    {
        var scenarios = await _repository.GetAllAsync(
            cancellationToken);

        return scenarios
            .Select(ScenarioDto.FromDomain)
            .ToArray();
    }
}

public sealed record GetScenarioQuery(Guid ScenarioId)
    : IRequest<Result<ScenarioDto>>;

public sealed class GetScenarioQueryValidator
    : AbstractValidator<GetScenarioQuery>
{
    public GetScenarioQueryValidator()
    {
        RuleFor(x => x.ScenarioId)
            .NotEmpty();
    }
}

public sealed class GetScenarioQueryHandler
    : IRequestHandler<GetScenarioQuery, Result<ScenarioDto>>
{
    private readonly IScenarioRepository _repository;

    public GetScenarioQueryHandler(
        IScenarioRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ScenarioDto>> Handle(
        GetScenarioQuery request,
        CancellationToken cancellationToken)
    {
        var scenario = await _repository.GetByIdAsync(
            request.ScenarioId,
            cancellationToken);

        if (scenario is null)
        {
            return Result<ScenarioDto>.Failure(
                new Error(
                    "SCENARIO_NOT_FOUND",
                    "Scenario does not exist."));
        }

        return Result<ScenarioDto>.Success(
            ScenarioDto.FromDomain(scenario));
    }
}
