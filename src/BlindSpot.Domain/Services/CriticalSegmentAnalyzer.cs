using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.ValueObjects;

namespace BlindSpot.Domain.Services;

public sealed class CriticalSegmentAnalyzer
{
    private readonly DijkstraPathfinder _pathfinder = new();

    private readonly AccessibilityEvaluator _evaluator = new();

    public IReadOnlyList<CriticalSegmentResult> Analyze(
        PedestrianNetwork network,
        IReadOnlyCollection<AccessibilityProfile> profiles,
        IReadOnlyCollection<Guid> origins,
        CancellationToken cancellationToken = default,
        AnalysisMode analysisMode = AnalysisMode.Verified)
    {
        ArgumentNullException.ThrowIfNull(network);
        ArgumentNullException.ThrowIfNull(profiles);
        ArgumentNullException.ThrowIfNull(origins);

        var validNodes = network.Nodes
            .Select(node => node.Id)
            .ToHashSet();

        var originIds = origins.Distinct().ToArray();

        if (originIds.Length == 0 ||
            originIds.Any(id => !validNodes.Contains(id)))
        {
            throw new ArgumentException(
                "Valid origin nodes are required.");
        }

        if (profiles.Count == 0 ||
            profiles.Select(x => x.Id).Distinct().Count() != profiles.Count)
        {
            throw new ArgumentException(
                "Unique mobility profiles are required.");
        }

        var results = new List<CriticalSegmentResult>();

        foreach (var profile in profiles)
        {
            var baseline = new List<BaselinePair>();

            foreach (var origin in originIds)
            {
                foreach (var destination in network.Destinations)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (origin == destination.NodeId)
                    {
                        continue;
                    }

                    var route = _pathfinder.FindRoute(
                        network,
                        origin,
                        destination.NodeId,
                        profile, analysisMode: analysisMode);

                    if (route.IsReachable)
                    {
                        baseline.Add(new BaselinePair(
                            origin,
                            destination,
                            route));
                    }
                }
            }

            foreach (var segment in network.Segments)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var evaluation = _evaluator.Evaluate(segment, profile, analysisMode);

                if (evaluation.Status != AccessibilityStatus.Accessible && !(analysisMode == AnalysisMode.Exploratory && evaluation.Status == AccessibilityStatus.Unknown))
                {
                    continue;
                }

                var blocked = new HashSet<Guid>
                {
                    segment.Id
                };

                int lost = 0;

                int essentialLost = 0;

                double additionalDistance = 0;

                foreach (var pair in baseline)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (!pair.Route.SegmentIds.Contains(segment.Id))
                    {
                        continue;
                    }

                    var alternative = _pathfinder.FindRoute(
                        network,
                        pair.OriginId,
                        pair.Destination.NodeId,
                        profile,
                        blocked, analysisMode);

                    if (!alternative.IsReachable)
                    {
                        lost++;

                        if (pair.Destination.IsEssential)
                        {
                            essentialLost++;
                        }

                        continue;
                    }

                    additionalDistance += Math.Max(
                        0,
                        alternative.DistanceMeters!.Value -
                        pair.Route.DistanceMeters!.Value);
                }

                var indicator = new AccessibilityIndicator(
                    baseline.Count,
                    baseline.Count - lost);

                results.Add(new CriticalSegmentResult(
                    segment.Id,
                    segment.Type.ToString(),
                    profile.Id,
                    profile.Name,
                    baseline.Count,
                    lost,
                    essentialLost,
                    indicator.Ari,
                    Math.Round(additionalDistance, 2),
                    lost + essentialLost * 2L));
            }
        }

        return results
            .OrderByDescending(item => item.WeightedCost)
            .ThenByDescending(item => item.AdditionalDistanceMeters)
            .ThenBy(item => item.SegmentId)
            .ThenBy(item => item.ProfileId)
            .ToArray();
    }

    private sealed record BaselinePair(
        Guid OriginId,
        Destination Destination,
        RouteResult Route);
}
