using BlindSpot.Application.Features.Zones.DTOs;
using BlindSpot.Application.Features.Zones.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpot.Presentation.Controllers;

[ApiController]
[Route("api/profiles")]
public sealed class ProfilesController : ControllerBase
{
    private readonly ISender _sender;

    public ProfilesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<ProfileDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProfiles(
        CancellationToken cancellationToken)
    {
        var profiles = await _sender.Send(
            new GetProfilesQuery(),
            cancellationToken);

        return Ok(profiles);
    }
}
