using BlindSpot.Domain.ValueObjects;

namespace BlindSpot.Domain.Entities;

public sealed class PedestrianNode
{
    private PedestrianNode() { Coordinate = null!; }

    public Guid Id { get; private set; }

    public Guid ZoneId { get; private set; }

    public GeoCoordinate Coordinate { get; private set; }

    public PedestrianNode(
        Guid zoneId,
        GeoCoordinate coordinate)
    {
        if (zoneId == Guid.Empty)
        {
            throw new ArgumentException(
                "Zone identifier cannot be empty.",
                nameof(zoneId));
        }

        ArgumentNullException.ThrowIfNull(coordinate);

        Id = Guid.NewGuid();
        ZoneId = zoneId;
        Coordinate = coordinate;
    }
}

