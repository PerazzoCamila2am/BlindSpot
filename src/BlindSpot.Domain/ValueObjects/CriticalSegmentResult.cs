namespace BlindSpot.Domain.ValueObjects;

public sealed record CriticalSegmentResult(
    Guid SegmentId,
    string SegmentType,
    Guid ProfileId,
    string ProfileName,
    int BaselineReachablePairs,
    int LostPairs,
    int EssentialLostPairs,
    double? Ari,
    double AdditionalDistanceMeters,
    long WeightedCost);
