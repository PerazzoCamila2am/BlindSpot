namespace BlindSpot.Domain.ValueObjects;

public sealed record RouteResult(
    bool IsReachable,
    double? DistanceMeters,
    IReadOnlyList<Guid> NodeIds,
    IReadOnlyList<Guid> SegmentIds)
{
    public static RouteResult Unreachable()
    {
        return new RouteResult(
            false,
            null,
            Array.Empty<Guid>(),
            Array.Empty<Guid>());
    }
}
