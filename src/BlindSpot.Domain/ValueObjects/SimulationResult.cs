namespace BlindSpot.Domain.ValueObjects;

public sealed record RouteImpact(
    Guid OriginNodeId,
    Guid DestinationId,
    Guid DestinationNodeId,
    string DestinationName,
    bool IsEssential,
    RouteResult BaselineRoute,
    RouteResult ImpactedRoute)
{
    public bool IsLost =>
        BaselineRoute.IsReachable &&
        !ImpactedRoute.IsReachable;

    public double? AdditionalDistanceMeters =>
        BaselineRoute.IsReachable &&
        ImpactedRoute.IsReachable
            ? ImpactedRoute.DistanceMeters -
              BaselineRoute.DistanceMeters
            : null;
}

public sealed record DailySimulationResult(
    DateOnly Date,
    Guid ProfileId,
    string ProfileName,
    IReadOnlyList<Guid> BlockedSegmentIds,
    AccessibilityIndicator Indicator,
    AccessibilityIndicator EssentialDestinationIndicator,
    IReadOnlyList<RouteImpact> Routes);

public sealed record ScenarioSimulationResult(
    Guid ScenarioId,
    Guid ZoneId,
    DateOnly StartDate,
    DateOnly EndDate,
    IReadOnlyList<DailySimulationResult> Days, string AnalysisMode = "Verified");

