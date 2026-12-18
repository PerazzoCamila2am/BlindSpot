using BlindSpot.Domain.Enums;
using BlindSpot.Domain.Entities;
using BlindSpot.Domain.ValueObjects;

namespace BlindSpot.Domain.Services;

public sealed class DijkstraPathfinder
{
    private readonly AccessibilityEvaluator _evaluator =
        new();

    public RouteResult FindRoute(
        PedestrianNetwork network,
        Guid originNodeId,
        Guid destinationNodeId,
        AccessibilityProfile profile,
        IReadOnlySet<Guid>? blockedSegmentIds = null,
        AnalysisMode analysisMode = AnalysisMode.Verified)
    {
        ArgumentNullException.ThrowIfNull(network);
        ArgumentNullException.ThrowIfNull(profile);

        var nodeIds = network.Nodes
            .Select(node => node.Id)
            .ToHashSet();

        if (!nodeIds.Contains(originNodeId))
        {
            throw new ArgumentException(
                "Origin node does not exist.",
                nameof(originNodeId));
        }

        if (!nodeIds.Contains(destinationNodeId))
        {
            throw new ArgumentException(
                "Destination node does not exist.",
                nameof(destinationNodeId));
        }

        if (originNodeId == destinationNodeId)
        {
            return new RouteResult(
                true,
                0,
                new[] { originNodeId },
                Array.Empty<Guid>());
        }

        var adjacency = nodeIds.ToDictionary(
            id => id,
            _ => new List<Edge>());

        foreach (var segment in network.Segments)
        {
            if (blockedSegmentIds?.Contains(segment.Id) == true)
            {
                continue;
            }

            var evaluation =
                _evaluator.Evaluate(segment, profile, analysisMode);

            if (!evaluation.IsAccessible &&
                !(analysisMode == AnalysisMode.Exploratory &&
                  evaluation.Status == AccessibilityStatus.Unknown))
            {
                continue;
            }

            adjacency[segment.FromNodeId].Add(
                new Edge(
                    segment.ToNodeId,
                    segment.Id,
                    segment.DistanceMeters));

            adjacency[segment.ToNodeId].Add(
                new Edge(
                    segment.FromNodeId,
                    segment.Id,
                    segment.DistanceMeters));
        }

        var distances = nodeIds.ToDictionary(
            id => id,
            _ => double.PositiveInfinity);

        var previous =
            new Dictionary<Guid, (Guid NodeId, Guid SegmentId)>();

        var queue = new PriorityQueue<Guid, double>();

        distances[originNodeId] = 0;

        queue.Enqueue(originNodeId, 0);

        while (queue.TryDequeue(
            out var current,
            out var currentDistance))
        {
            if (currentDistance > distances[current])
            {
                continue;
            }

            if (current == destinationNodeId)
            {
                break;
            }

            foreach (var edge in adjacency[current])
            {
                var candidateDistance =
                    currentDistance + edge.Distance;

                if (candidateDistance >=
                    distances[edge.TargetNodeId])
                {
                    continue;
                }

                distances[edge.TargetNodeId] =
                    candidateDistance;

                previous[edge.TargetNodeId] =
                    (current, edge.SegmentId);

                queue.Enqueue(
                    edge.TargetNodeId,
                    candidateDistance);
            }
        }

        if (double.IsPositiveInfinity(
            distances[destinationNodeId]))
        {
            return RouteResult.Unreachable();
        }

        var routeNodes = new List<Guid>();
        var routeSegments = new List<Guid>();

        var cursor = destinationNodeId;

        routeNodes.Add(cursor);

        while (cursor != originNodeId)
        {
            var step = previous[cursor];

            routeSegments.Add(step.SegmentId);

            cursor = step.NodeId;

            routeNodes.Add(cursor);
        }

        routeNodes.Reverse();
        routeSegments.Reverse();

        return new RouteResult(
            true,
            distances[destinationNodeId],
            routeNodes.AsReadOnly(),
            routeSegments.AsReadOnly());
    }

    private sealed record Edge(
        Guid TargetNodeId,
        Guid SegmentId,
        double Distance);
}
