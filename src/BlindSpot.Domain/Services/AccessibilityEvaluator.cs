using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.ValueObjects;

namespace BlindSpot.Domain.Services;

public sealed class AccessibilityEvaluator
{
    public AccessibilityEvaluation Evaluate(
        PedestrianSegment segment,
        AccessibilityProfile profile, AnalysisMode analysisMode = AnalysisMode.Verified)
    {
        ArgumentNullException.ThrowIfNull(segment);
        ArgumentNullException.ThrowIfNull(profile);

        var attributes = analysisMode == AnalysisMode.Exploratory
            ? ExploratoryAccessibilityModel.Resolve(segment)
            : segment.Accessibility;

        var barriers = new List<string>();
        var unknowns = new List<string>();

        EvaluateWidth(attributes, profile, barriers, unknowns);
        EvaluateSlope(attributes, profile, barriers, unknowns);
        EvaluateSteps(attributes, segment, profile, barriers, unknowns);
        EvaluateObstacle(attributes, barriers, unknowns);
        EvaluateCurbRamp(segment, profile, barriers, unknowns);
        EvaluateSurface(attributes, profile, barriers, unknowns);

        if (segment.VerificationStatus !=
            VerificationStatus.Verified)
        {
            unknowns.Add("DATA_NOT_VERIFIED");
        }

        if (barriers.Count > 0)
        {
            return new AccessibilityEvaluation(
                AccessibilityStatus.Inaccessible,
                barriers.Concat(unknowns));
        }

        if (unknowns.Count > 0)
        {
            return new AccessibilityEvaluation(
                AccessibilityStatus.Unknown,
                unknowns);
        }

        return new AccessibilityEvaluation(
            AccessibilityStatus.Accessible,
            Array.Empty<string>());
    }

    private static void EvaluateWidth(
        AccessibilityAttributes attributes,
        AccessibilityProfile profile,
        List<string> barriers,
        List<string> unknowns)
    {
        if (!profile.MinimumWidthMeters.HasValue)
        {
            return;
        }

        if (!attributes.WidthMeters.HasValue)
        {
            unknowns.Add("WIDTH_UNKNOWN");
        }
        else if (attributes.WidthMeters.Value <
                 profile.MinimumWidthMeters.Value)
        {
            barriers.Add("INSUFFICIENT_WIDTH");
        }
    }

    private static void EvaluateSlope(
        AccessibilityAttributes attributes,
        AccessibilityProfile profile,
        List<string> barriers,
        List<string> unknowns)
    {
        if (!profile.MaximumSlopePercentage.HasValue)
        {
            return;
        }

        if (!attributes.SlopePercentage.HasValue)
        {
            unknowns.Add("SLOPE_UNKNOWN");
        }
        else if (attributes.SlopePercentage.Value >
                 profile.MaximumSlopePercentage.Value)
        {
            barriers.Add("EXCESSIVE_SLOPE");
        }
    }

    private static void EvaluateSteps(AccessibilityAttributes attributes,
        PedestrianSegment segment,
        AccessibilityProfile profile,
        List<string> barriers,
        List<string> unknowns)
    {
        if (!profile.MaximumSteps.HasValue)
        {
            return;
        }

        if (segment.Type == SegmentType.Stairs &&
            profile.MaximumSteps.Value == 0)
        {
            barriers.Add("STAIRS_NOT_ALLOWED");
            return;
        }

        if (!attributes.StepCount.HasValue)
        {
            unknowns.Add("STEP_COUNT_UNKNOWN");
        }
        else if (attributes.StepCount.Value >
                 profile.MaximumSteps.Value)
        {
            barriers.Add("EXCESSIVE_STEPS");
        }
    }

    private static void EvaluateObstacle(
        AccessibilityAttributes attributes,
        List<string> barriers,
        List<string> unknowns)
    {
        if (!attributes.HasObstacle.HasValue)
        {
            unknowns.Add("OBSTACLE_STATUS_UNKNOWN");
        }
        else if (attributes.HasObstacle.Value)
        {
            barriers.Add("OBSTACLE_PRESENT");
        }
    }

    private static void EvaluateCurbRamp(
        PedestrianSegment segment,
        AccessibilityProfile profile,
        List<string> barriers,
        List<string> unknowns)
    {
        if (!profile.RequiresCurbRamp ||
            segment.Type != SegmentType.PedestrianCrossing)
        {
            return;
        }

        if (!segment.Accessibility.HasCurbRamp.HasValue)
        {
            unknowns.Add("CURB_RAMP_UNKNOWN");
        }
        else if (!segment.Accessibility.HasCurbRamp.Value)
        {
            barriers.Add("CURB_RAMP_REQUIRED");
        }
    }

    private static void EvaluateSurface(
        AccessibilityAttributes attributes,
        AccessibilityProfile profile,
        List<string> barriers,
        List<string> unknowns)
    {
        if (!profile.RequiresStableSurface)
        {
            return;
        }

        if (!attributes.IsSurfaceStable.HasValue)
        {
            unknowns.Add("SURFACE_STATUS_UNKNOWN");
        }
        else if (!attributes.IsSurfaceStable.Value)
        {
            barriers.Add("UNSTABLE_SURFACE");
        }
    }
}
