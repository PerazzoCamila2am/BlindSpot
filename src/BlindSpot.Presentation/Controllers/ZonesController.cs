using BlindSpot.Application.Features.Zones.DTOs;
using BlindSpot.Application.Features.Zones.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpot.Presentation.Controllers;

[ApiController]
[Route("api/zones")]
public sealed class ZonesController : ControllerBase
{
    private readonly ISender _sender;

    public ZonesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<ZoneDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetZones(
        CancellationToken cancellationToken)
    {
        var zones = await _sender.Send(
            new GetZonesQuery(),
            cancellationToken);

        return Ok(zones);
    }

    [HttpGet("{zoneId}/network")]
    [ProducesResponseType(
        typeof(NetworkDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetNetwork(
        Guid zoneId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetNetworkQuery(zoneId),
            cancellationToken);

        if (result.IsFailure)
        {
            return Problem(
                title: result.Error.Code,
                detail: result.Error.Message,
                statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(result.Value);
    }
}
