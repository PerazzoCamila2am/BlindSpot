using BlindSpot.Presentation.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using BlindSpot.Application.Common;
using BlindSpot.Application.Features.Scenarios.Commands;
using BlindSpot.Application.Features.Scenarios.DTOs;
using BlindSpot.Application.Features.Scenarios.Queries;
using BlindSpot.Application.Features.Simulations.DTOs;
using BlindSpot.Application.Features.Simulations.Queries;
using BlindSpot.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpot.Presentation.Controllers;

[ApiController]
[Route("api/scenarios")]
public sealed class ScenariosController : ControllerBase
{
    private readonly ISender _sender;

    public ScenariosController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<ScenarioDto>), 200)]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var scenarios = await _sender.Send(
            new GetScenariosQuery(),
            cancellationToken);

        return Ok(scenarios);
    }

    [HttpGet("{scenarioId}")]
    [ProducesResponseType(typeof(ScenarioDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<IActionResult> GetById(
        Guid scenarioId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetScenarioQuery(scenarioId),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : MapError(result.Error);
    }

    [HttpPost]
    [Authorize(Policy = BlindSpotRoles.PlanningPolicy)]
    [ProducesResponseType(typeof(ScenarioDto), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> Create(
        CreateScenarioRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateScenarioCommand(request),
            cancellationToken);

        if (result.IsFailure)
        {
            return MapError(result.Error);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { scenarioId = result.Value.Id },
            result.Value);
    }

    [HttpPost("{scenarioId}/simulate")]
    [Authorize(Policy = BlindSpotRoles.PlanningPolicy)]
    [EnableRateLimiting("computational")]
    [ProducesResponseType(typeof(ScenarioSimulationResult), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> Simulate(
        Guid scenarioId,
        SimulationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new SimulateScenarioQuery(scenarioId, request),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : MapError(result.Error);
    }

    private IActionResult MapError(Error error)
    {
        var status = error.Code switch
        {
            "SCENARIO_NOT_FOUND" => 404,
            "ZONE_NOT_FOUND" => 404,
            _ => 400
        };

        return Problem(
            title: error.Code,
            detail: error.Message,
            statusCode: status);
    }
}



