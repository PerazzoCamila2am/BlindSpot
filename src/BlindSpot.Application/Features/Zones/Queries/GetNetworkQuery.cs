using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Application.Common;
using BlindSpot.Application.Features.Zones.DTOs;
using FluentValidation;
using MediatR;

namespace BlindSpot.Application.Features.Zones.Queries;

public sealed record GetNetworkQuery(Guid ZoneId)
    : IRequest<Result<NetworkDto>>;

public sealed class GetNetworkQueryValidator
    : AbstractValidator<GetNetworkQuery>
{
    public GetNetworkQueryValidator()
    {
        RuleFor(x => x.ZoneId)
            .NotEmpty()
            .WithMessage("Zone identifier is required.");
    }
}

public sealed class GetNetworkQueryHandler
    : IRequestHandler<GetNetworkQuery, Result<NetworkDto>>
{
    private readonly IUrbanNetworkRepository _repository;

    public GetNetworkQueryHandler(
        IUrbanNetworkRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<NetworkDto>> Handle(
        GetNetworkQuery request,
        CancellationToken cancellationToken)
    {
        var network = await _repository.GetNetworkAsync(
            request.ZoneId,
            cancellationToken);

        if (network is null)
        {
            return Result<NetworkDto>.Failure(
                new Error(
                    "ZONE_NOT_FOUND",
                    "The requested urban zone does not exist."));
        }

        var zone = new ZoneDto(
            network.Zone.Id,
            network.Zone.Name,
            network.Zone.City,
            network.Zone.Country);

        var nodes = network.Nodes.Select(node =>
            new NodeDto(
                node.Id,
                node.Coordinate.Latitude,
                node.Coordinate.Longitude))
            .ToArray();

        var segments = network.Segments.Select(segment =>
            new SegmentDto(
                segment.Id,
                segment.FromNodeId,
                segment.ToNodeId,
                segment.DistanceMeters,
                segment.Type.ToString(),
                segment.VerificationStatus.ToString(),
                segment.Accessibility.WidthMeters,
                segment.Accessibility.SlopePercentage,
                segment.Accessibility.StepCount,
                segment.Accessibility.HasObstacle,
                segment.Accessibility.HasCurbRamp,
                segment.Accessibility.IsSurfaceStable, segment.StreetName, segment.OsmWayId, segment.IsEstimatedGeometry))
            .ToArray();

        var destinations = network.Destinations.Select(destination =>
            new DestinationDto(
                destination.Id,
                destination.NodeId,
                destination.Name,
                destination.Type.ToString(),
                destination.IsEssential, destination.SourceLatitude, destination.SourceLongitude, destination.OsmNodeId))
            .ToArray();

        return Result<NetworkDto>.Success(
            new NetworkDto(
                zone,
                nodes,
                segments,
                destinations));
    }
}


