using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Application.Features.Zones.DTOs;
using MediatR;

namespace BlindSpot.Application.Features.Zones.Queries;

public sealed record GetProfilesQuery
    : IRequest<IReadOnlyList<ProfileDto>>;

public sealed class GetProfilesQueryHandler
    : IRequestHandler<GetProfilesQuery, IReadOnlyList<ProfileDto>>
{
    private readonly IUrbanNetworkRepository _repository;

    public GetProfilesQueryHandler(
        IUrbanNetworkRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ProfileDto>> Handle(
        GetProfilesQuery request,
        CancellationToken cancellationToken)
    {
        var profiles = await _repository.GetProfilesAsync(
            cancellationToken);

        return profiles.Select(profile =>
            new ProfileDto(
                profile.Id,
                profile.Name,
                profile.Type.ToString(),
                profile.MinimumWidthMeters,
                profile.MaximumSlopePercentage,
                profile.MaximumSteps,
                profile.RequiresCurbRamp,
                profile.RequiresStableSurface))
            .ToArray();
    }
}
