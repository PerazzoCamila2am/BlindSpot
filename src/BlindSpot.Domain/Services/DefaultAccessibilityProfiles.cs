using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;

namespace BlindSpot.Domain.Services;

public static class DefaultAccessibilityProfiles
{
    public static IReadOnlyList<AccessibilityProfile> Create()
    {
        return new List<AccessibilityProfile>
        {
            new(
                name: "Peaton convencional",
                type: MobilityType.StandardPedestrian),

            new(
                name: "Silla de ruedas",
                type: MobilityType.Wheelchair,
                minimumWidthMeters: 1.2,
                maximumSlopePercentage: 8,
                maximumSteps: 0,
                requiresCurbRamp: true,
                requiresStableSurface: true),

            new(
                name: "Movilidad reducida",
                type: MobilityType.ReducedMobility,
                minimumWidthMeters: 0.9,
                maximumSlopePercentage: 10,
                maximumSteps: 2,
                requiresCurbRamp: false,
                requiresStableSurface: true)
        }.AsReadOnly();
    }
}
