using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.ValueObjects;

namespace BlindSpot.Domain.Services;

public static class ExploratoryAccessibilityModel
{
    public static AccessibilityAttributes Resolve(
        PedestrianSegment segment)
    {
        var actual = segment.Accessibility;

        if (segment.OsmWayId is null ||
            segment.VerificationStatus == VerificationStatus.Verified)
            return actual;

        return new AccessibilityAttributes(
            widthMeters: actual.WidthMeters ??
                (segment.Type == SegmentType.PedestrianPath ? 2.0 : 1.5),

            slopePercentage: actual.SlopePercentage ?? 2.0,

            stepCount: actual.StepCount ??
                (segment.Type == SegmentType.Stairs ? (int?)null : 0),

            hasObstacle: actual.HasObstacle ?? false,

            hasCurbRamp: actual.HasCurbRamp ??
                (segment.Type == SegmentType.PedestrianCrossing
                    ? true : (bool?)null),

            isSurfaceStable: actual.IsSurfaceStable ?? true);
    }
}
