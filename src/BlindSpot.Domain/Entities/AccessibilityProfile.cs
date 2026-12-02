using BlindSpot.Domain.Enums;

namespace BlindSpot.Domain.Entities;

public sealed class AccessibilityProfile
{
    private AccessibilityProfile() { Name = null!; }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public MobilityType Type { get; private set; }

    public double? MinimumWidthMeters { get; private set; }

    public double? MaximumSlopePercentage { get; private set; }

    public int? MaximumSteps { get; private set; }

    public bool RequiresCurbRamp { get; private set; }

    public bool RequiresStableSurface { get; private set; }

    public AccessibilityProfile(
        string name,
        MobilityType type,
        double? minimumWidthMeters = null,
        double? maximumSlopePercentage = null,
        int? maximumSteps = null,
        bool requiresCurbRamp = false,
        bool requiresStableSurface = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }

        if (minimumWidthMeters.HasValue &&
            (!double.IsFinite(minimumWidthMeters.Value) ||
             minimumWidthMeters.Value <= 0))
        {
            throw new ArgumentOutOfRangeException(
                nameof(minimumWidthMeters));
        }

        if (maximumSlopePercentage.HasValue &&
            (!double.IsFinite(maximumSlopePercentage.Value) ||
             maximumSlopePercentage.Value < 0))
        {
            throw new ArgumentOutOfRangeException(
                nameof(maximumSlopePercentage));
        }

        if (maximumSteps.HasValue &&
            maximumSteps.Value < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maximumSteps));
        }

        Id = Guid.NewGuid();

        Name = name.Trim();
        Type = type;

        MinimumWidthMeters = minimumWidthMeters;
        MaximumSlopePercentage = maximumSlopePercentage;
        MaximumSteps = maximumSteps;

        RequiresCurbRamp = requiresCurbRamp;
        RequiresStableSurface = requiresStableSurface;
    }
}

