using System.Globalization;
using BlindSpot.Domain.ValueObjects;

namespace BlindSpot.Infrastructure.Geospatial;

public static class OsmAccessibilityMapper
{
    public static AccessibilityAttributes Map(
        IReadOnlyDictionary<string, string> tags)
    {
        var width = ParseWidth(
            tags.GetValueOrDefault("width"));

        var slope = ParseSlope(
            tags.GetValueOrDefault("incline"));

        var steps = ParseSteps(
            tags.GetValueOrDefault("step_count"));

        bool? stableSurface =
            tags.GetValueOrDefault("surface") switch
            {
                "asphalt" or "concrete"
                    or "paving_stones" => true,

                "sand" or "mud" => false,

                _ => null
            };

        return new AccessibilityAttributes(
            widthMeters: width,
            slopePercentage: slope,
            stepCount: steps,
            hasObstacle: null,
            hasCurbRamp: null,
            isSurfaceStable: stableSurface);
    }

    private static double? ParseWidth(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        if (value.EndsWith(" m"))
            value = value[..^2].Trim();

        return double.TryParse(
            value,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out var result)
            && double.IsFinite(result)
            && result > 0
                ? result
                : null;
    }

    private static double? ParseSlope(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        if (!value.EndsWith("%"))
            return null;

        value = value[..^1];

        return double.TryParse(
            value,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out var result)
            && double.IsFinite(result)
                ? Math.Abs(result)
                : null;
    }

    private static int? ParseSteps(string? value)
    {
        return int.TryParse(value, out var result)
            && result >= 0
                ? result
                : null;
    }
}
