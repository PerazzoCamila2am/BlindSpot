using BlindSpot.Presentation.Security;
using Microsoft.AspNetCore.Authorization;
using BlindSpot.Application.Features.Optimizations.DTOs;
using BlindSpot.Application.Features.Optimizations.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpot.Presentation.Controllers;

[ApiController]
[Route("api/scenarios/{scenarioId}/optimize")]
public sealed class OptimizationController : ControllerBase
{
    private readonly ISender _sender;

    public OptimizationController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [Authorize(Policy = BlindSpotRoles.PlanningPolicy)]
    [ProducesResponseType(typeof(OptimizationResponse), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> Optimize(
        Guid scenarioId,
        OptimizationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new OptimizeScenarioQuery(
                scenarioId,
                request),
            cancellationToken);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        var status = result.Error.Code switch
        {
            "SCENARIO_NOT_FOUND" => 404,
            "ZONE_NOT_FOUND" => 404,
            _ => 400
        };

        return Problem(
            title: result.Error.Code,
            detail: result.Error.Message,
            statusCode: status);
    }
}


