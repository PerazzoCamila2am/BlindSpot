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

    public double? SourceLatitude { get; private set; }

    public double? SourceLongitude { get; private set; }

    public long? OsmNodeId { get; private set; }

    public void SetGeographicLocation(
        double latitude,
        double longitude,
        long osmNodeId)
    {
        if (!double.IsFinite(latitude) ||
            latitude < -90 || latitude > 90)
        {
            throw new ArgumentOutOfRangeException(nameof(latitude));
        }

        if (!double.IsFinite(longitude) ||
            longitude < -180 || longitude > 180)
        {
            throw new ArgumentOutOfRangeException(nameof(longitude));
        }

        if (osmNodeId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(osmNodeId));
        }

        SourceLatitude = latitude;
        SourceLongitude = longitude;
        OsmNodeId = osmNodeId;
    }
}


