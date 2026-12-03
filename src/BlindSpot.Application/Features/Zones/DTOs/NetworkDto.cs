namespace BlindSpot.Application.Features.Zones.DTOs;

public sealed record NodeDto(
    Guid Id,
    double Latitude,
    double Longitude);

public sealed record SegmentDto(
    Guid Id,
    Guid FromNodeId,
    Guid ToNodeId,
    double DistanceMeters,
    string Type,
    string VerificationStatus,
    double? WidthMeters,
    double? SlopePercentage,
    int? StepCount,
    bool? HasObstacle,
    bool? HasCurbRamp,
    bool? IsSurfaceStable,
    string? StreetName = null,
    long? OsmWayId = null,
    bool IsEstimatedGeometry = false);

public sealed record DestinationDto(
    Guid Id,
    Guid NodeId,
    string Name,
    string Type,
    bool IsEssential, double? SourceLatitude = null, double? SourceLongitude = null, long? OsmNodeId = null);

public sealed record NetworkDto(
    ZoneDto Zone,
    IReadOnlyList<NodeDto> Nodes,
    IReadOnlyList<SegmentDto> Segments,
    IReadOnlyList<DestinationDto> Destinations);

public sealed record ProfileDto(
    Guid Id,
    string Name,
    string Type,
    double? MinimumWidthMeters,
    double? MaximumSlopePercentage,
    int? MaximumSteps,
    bool RequiresCurbRamp,
    bool RequiresStableSurface);


