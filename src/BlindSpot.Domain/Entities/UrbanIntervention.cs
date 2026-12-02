using BlindSpot.Domain.Enums;

namespace BlindSpot.Domain.Entities;

public sealed class UrbanIntervention
{
    private UrbanIntervention()
    {
        Name = null!;
    }

    public Guid Id { get; private set; }

    public Guid ScenarioId { get; private set; }

    public string Name { get; private set; }

    public InterventionType Type { get; private set; }

    public DateOnly StartDate { get; private set; }

    public int DurationDays { get; private set; }

    public Guid[] BlockedSegmentIds { get; private set; } = [];

    public DateOnly EndDate =>
        StartDate.AddDays(DurationDays);

    public UrbanIntervention(
        Guid scenarioId,
        string name,
        InterventionType type,
        DateOnly startDate,
        int durationDays,
        IEnumerable<Guid> blockedSegmentIds)
    {
        if (scenarioId == Guid.Empty)
        {
            throw new ArgumentException(nameof(scenarioId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(blockedSegmentIds);

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }

        if (durationDays <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(durationDays));
        }

        var segments = blockedSegmentIds.Distinct().ToArray();

        if (segments.Length == 0 ||
            segments.Contains(Guid.Empty))
        {
            throw new ArgumentException(
                "At least one valid segment is required.",
                nameof(blockedSegmentIds));
        }

        _ = startDate.AddDays(durationDays);

        Id = Guid.NewGuid();
        ScenarioId = scenarioId;
        Name = name.Trim();
        Type = type;
        StartDate = startDate;
        DurationDays = durationDays;
        BlockedSegmentIds = segments;
    }

    public bool IsActiveOn(DateOnly date)
    {
        return date >= StartDate && date < EndDate;
    }
}
