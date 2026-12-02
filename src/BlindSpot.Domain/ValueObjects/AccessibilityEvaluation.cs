using BlindSpot.Domain.Enums;

namespace BlindSpot.Domain.ValueObjects;

public sealed class AccessibilityEvaluation
{
    public AccessibilityStatus Status { get; }

    public IReadOnlyList<string> Reasons { get; }

    public bool IsAccessible =>
        Status == AccessibilityStatus.Accessible;

    public AccessibilityEvaluation(
        AccessibilityStatus status,
        IEnumerable<string> reasons)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status));
        }

        ArgumentNullException.ThrowIfNull(reasons);

        Status = status;

        Reasons = Array.AsReadOnly(
            reasons.ToArray());
    }
}
