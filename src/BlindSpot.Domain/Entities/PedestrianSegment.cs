using BlindSpot.Domain.Enums;
using BlindSpot.Domain.ValueObjects;

namespace BlindSpot.Domain.Entities;

public sealed class PedestrianSegment
{
    private PedestrianSegment() { Accessibility = null!; }

    public Guid Id { get; private set; }

    public Guid ZoneId { get; private set; }

    public Guid FromNodeId { get; private set; }

    public Guid ToNodeId { get; private set; }

    public double DistanceMeters { get; private set; }

    public SegmentType Type { get; private set; }

    public AccessibilityAttributes Accessibility { get; private set; }

    public VerificationStatus VerificationStatus { get; private set; }

    public PedestrianSegment(
        PedestrianNode fromNode,
        PedestrianNode toNode,
        double distanceMeters,
        SegmentType type,
        AccessibilityAttributes accessibility,
        VerificationStatus verificationStatus =
            VerificationStatus.Unknown)
    {
        ArgumentNullException.ThrowIfNull(fromNode);
        ArgumentNullException.ThrowIfNull(toNode);
        ArgumentNullException.ThrowIfNull(accessibility);

        if (fromNode.Id == toNode.Id)
        {
            throw new ArgumentException(
                "A segment must connect two different nodes.");
        }

        if (fromNode.ZoneId != toNode.ZoneId)
        {
            throw new ArgumentException(
                "Both nodes must belong to the same zone.");
        }

        if (!double.IsFinite(distanceMeters) ||
            distanceMeters <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(distanceMeters));
        }

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }

        if (!Enum.IsDefined(verificationStatus))
        {
            throw new ArgumentOutOfRangeException(
                nameof(verificationStatus));
        }

        Id = Guid.NewGuid();
        ZoneId = fromNode.ZoneId;
        FromNodeId = fromNode.Id;
        ToNodeId = toNode.Id;
        DistanceMeters = distanceMeters;
        Type = type;
        Accessibility = accessibility;
        VerificationStatus = verificationStatus;
    }

    public string? StreetName { get; private set; }

    public long? OsmWayId { get; private set; }

    public bool IsEstimatedGeometry { get; private set; }

    public void SetGeographicMetadata(
        string? streetName,
        long osmWayId,
        bool isEstimatedGeometry)
    {
        if (osmWayId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(osmWayId));
        }

        StreetName = string.IsNullOrWhiteSpace(streetName)
            ? null
            : streetName.Trim();

        OsmWayId = osmWayId;

        IsEstimatedGeometry = isEstimatedGeometry;
    }

    public void UpdateAccessibility(
        AccessibilityAttributes accessibility)
    {
        ArgumentNullException.ThrowIfNull(accessibility);

        Accessibility = accessibility;
    }
}



