namespace BlindSpot.Domain.ValueObjects;

public sealed record AccessibilityIndicator
{
    public int BaselineReachablePairs { get; }

    public int RetainedReachablePairs { get; }

    public int LostPairs =>
        BaselineReachablePairs - RetainedReachablePairs;

    public double? Ari =>
        BaselineReachablePairs == 0
            ? null
            : Math.Round(
                RetainedReachablePairs * 100.0 /
                BaselineReachablePairs,
                2);

    public AccessibilityIndicator(
        int baselineReachablePairs,
        int retainedReachablePairs)
    {
        if (baselineReachablePairs < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(baselineReachablePairs));
        }

        if (retainedReachablePairs < 0 ||
            retainedReachablePairs > baselineReachablePairs)
        {
            throw new ArgumentOutOfRangeException(
                nameof(retainedReachablePairs));
        }

        BaselineReachablePairs = baselineReachablePairs;
        RetainedReachablePairs = retainedReachablePairs;
    }
}
