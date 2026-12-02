namespace BlindSpot.Domain.Entities;

public sealed class Scenario
{
    private readonly List<UrbanIntervention> _interventions = [];

    private Scenario()
    {
        Name = null!;
    }

    public Guid Id { get; private set; }

    public Guid ZoneId { get; private set; }

    public string Name { get; private set; }

    public DateOnly StartDate { get; private set; }

    public DateOnly EndDate { get; private set; }

    public IReadOnlyCollection<UrbanIntervention> Interventions =>
        _interventions.AsReadOnly();

    public Scenario(
        Guid zoneId,
        string name,
        DateOnly startDate,
        DateOnly endDate)
    {
        if (zoneId == Guid.Empty)
        {
            throw new ArgumentException(nameof(zoneId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (endDate <= startDate)
        {
            throw new ArgumentException(
                "End date must be after start date.");
        }

        Id = Guid.NewGuid();
        ZoneId = zoneId;
        Name = name.Trim();
        StartDate = startDate;
        EndDate = endDate;
    }

    public void AddIntervention(UrbanIntervention intervention)
    {
        ArgumentNullException.ThrowIfNull(intervention);

        if (intervention.ScenarioId != Id)
        {
            throw new InvalidOperationException(
                "Intervention belongs to another scenario.");
        }

        if (intervention.StartDate < StartDate ||
            intervention.EndDate > EndDate)
        {
            throw new InvalidOperationException(
                "Intervention is outside the scenario horizon.");
        }

        if (_interventions.Any(x => x.Id == intervention.Id))
        {
            throw new InvalidOperationException(
                "Intervention already exists.");
        }

        _interventions.Add(intervention);
    }

    public IReadOnlySet<Guid> GetBlockedSegments(DateOnly date)
    {
        return _interventions
            .Where(x => x.IsActiveOn(date))
            .SelectMany(x => x.BlockedSegmentIds)
            .ToHashSet();
    }
}
