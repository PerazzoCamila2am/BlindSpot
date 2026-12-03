using BlindSpot.Presentation.Security;
using Microsoft.AspNetCore.Authorization;
using BlindSpot.Application.Features.Analytics.Queries;
using BlindSpot.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpot.Presentation.Controllers;

[ApiController]
[Route("api/zones/{zoneId}/critical-segments")]
public sealed class CriticalSegmentsController : ControllerBase
{
    private readonly ISender _sender;

    public CriticalSegmentsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [Authorize(Policy = BlindSpotRoles.PlanningPolicy)]
    [ProducesResponseType(
        typeof(IReadOnlyList<CriticalSegmentResult>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> Analyze(
        Guid zoneId,
        CriticalSegmentsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetCriticalSegmentsQuery(zoneId, request),
            cancellationToken);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(
            title: result.Error.Code,
            detail: result.Error.Message,
            statusCode:
                result.Error.Code == "ZONE_NOT_FOUND"
                    ? 404
                    : 400);
    }
}


