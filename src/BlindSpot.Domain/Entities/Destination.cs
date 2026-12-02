using BlindSpot.Domain.Enums;

namespace BlindSpot.Domain.Entities;

public sealed class Destination
{
    private Destination() { Name = null!; }

    public Guid Id { get; private set; }

    public Guid ZoneId { get; private set; }

    public Guid NodeId { get; private set; }

    public string Name { get; private set; }

    public DestinationType Type { get; private set; }

    public bool IsEssential { get; private set; }

    public Destination(
        PedestrianNode node,
        string name,
        DestinationType type,
        bool isEssential = false)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }

        Id = Guid.NewGuid();
        ZoneId = node.ZoneId;
        NodeId = node.Id;
        Name = name.Trim();
        Type = type;
        IsEssential = isEssential;
    }
}

