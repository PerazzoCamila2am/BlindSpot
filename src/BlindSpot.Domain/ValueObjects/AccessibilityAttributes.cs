namespace BlindSpot.Domain.ValueObjects;

public sealed record AccessibilityAttributes
{
    public double? WidthMeters { get; }

    public double? SlopePercentage { get; }

    public int? StepCount { get; }

    public bool? HasObstacle { get; }

    public bool? HasCurbRamp { get; }

    public bool? IsSurfaceStable { get; }

    public AccessibilityAttributes(
        double? widthMeters = null,
        double? slopePercentage = null,
        int? stepCount = null,
        bool? hasObstacle = null,
        bool? hasCurbRamp = null,
        bool? isSurfaceStable = null)
    {
        if (widthMeters.HasValue &&
            (!double.IsFinite(widthMeters.Value) ||
             widthMeters.Value <= 0))
        {
            throw new ArgumentOutOfRangeException(
                nameof(widthMeters),
                "Width must be a positive finite number.");
        }

        if (slopePercentage.HasValue &&
            (!double.IsFinite(slopePercentage.Value) ||
             slopePercentage.Value < 0))
        {
            throw new ArgumentOutOfRangeException(
                nameof(slopePercentage),
                "Slope magnitude must be a non-negative finite number.");
        }

        if (stepCount.HasValue && stepCount.Value < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(stepCount),
                "Step count cannot be negative.");
        }

        WidthMeters = widthMeters;
        SlopePercentage = slopePercentage;
        StepCount = stepCount;
        HasObstacle = hasObstacle;
        HasCurbRamp = hasCurbRamp;
        IsSurfaceStable = isSurfaceStable;
    }
}
