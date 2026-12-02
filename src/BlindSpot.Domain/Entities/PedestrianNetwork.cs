namespace BlindSpot.Domain.Entities;

public sealed class PedestrianNetwork
{
    private readonly Dictionary<Guid, PedestrianNode> _nodes =
        new();

    private readonly Dictionary<Guid, PedestrianSegment> _segments =
        new();

    private readonly Dictionary<Guid, Destination> _destinations =
        new();

    public UrbanZone Zone { get; }

    public IReadOnlyCollection<PedestrianNode> Nodes =>
        _nodes.Values;

    public IReadOnlyCollection<PedestrianSegment> Segments =>
        _segments.Values;

    public IReadOnlyCollection<Destination> Destinations =>
        _destinations.Values;

    public PedestrianNetwork(UrbanZone zone)
    {
        ArgumentNullException.ThrowIfNull(zone);

        Zone = zone;
    }

    public void AddNode(PedestrianNode node)
    {
        ArgumentNullException.ThrowIfNull(node);

        EnsureSameZone(node.ZoneId);

        if (!_nodes.TryAdd(node.Id, node))
        {
            throw new InvalidOperationException(
                "The node already exists.");
        }
    }

    public void AddSegment(PedestrianSegment segment)
    {
        ArgumentNullException.ThrowIfNull(segment);

        EnsureSameZone(segment.ZoneId);

        if (!_nodes.ContainsKey(segment.FromNodeId) ||
            !_nodes.ContainsKey(segment.ToNodeId))
        {
            throw new InvalidOperationException(
                "Both segment nodes must exist in the network.");
        }

        if (!_segments.TryAdd(segment.Id, segment))
        {
            throw new InvalidOperationException(
                "The segment already exists.");
        }
    }

    public void AddDestination(Destination destination)
    {
        ArgumentNullException.ThrowIfNull(destination);

        EnsureSameZone(destination.ZoneId);

        if (!_nodes.ContainsKey(destination.NodeId))
        {
            throw new InvalidOperationException(
                "The destination node must exist in the network.");
        }

        if (!_destinations.TryAdd(destination.Id, destination))
        {
            throw new InvalidOperationException(
                "The destination already exists.");
        }
    }

    private void EnsureSameZone(Guid zoneId)
    {
        if (zoneId != Zone.Id)
        {
            throw new InvalidOperationException(
                "The element must belong to the network zone.");
        }
    }
}
