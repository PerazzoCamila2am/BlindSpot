using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Application.Features.Zones.DTOs;
using MediatR;

namespace BlindSpot.Application.Features.Zones.Queries;

public sealed record GetZonesQuery
    : IRequest<IReadOnlyList<ZoneDto>>;

public sealed class GetZonesQueryHandler
    : IRequestHandler<GetZonesQuery, IReadOnlyList<ZoneDto>>
{
    private readonly IUrbanNetworkRepository _repository;

    public GetZonesQueryHandler(
        IUrbanNetworkRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ZoneDto>> Handle(
        GetZonesQuery request,
        CancellationToken cancellationToken)
    {
        var zones = await _repository.GetZonesAsync(
            cancellationToken);

        return zones.Select(zone => new ZoneDto(
            zone.Id,
            zone.Name,
            zone.City,
            zone.Country)).ToArray();
    }
}
