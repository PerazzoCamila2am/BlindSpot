using BlindSpot.Domain.Enums;
using BlindSpot.Domain.Entities;
using BlindSpot.Domain.ValueObjects;

namespace BlindSpot.Domain.Services;

public sealed class AccessibilitySimulationEngine
{
    private readonly DijkstraPathfinder _pathfinder = new();

    public ScenarioSimulationResult Simulate(
        PedestrianNetwork network,
        Scenario scenario,
        IReadOnlyCollection<AccessibilityProfile> profiles,
        IReadOnlyCollection<Guid> originNodeIds,
        CancellationToken cancellationToken = default,
        AnalysisMode analysisMode = AnalysisMode.Verified)
    {
        ArgumentNullException.ThrowIfNull(network);
        ArgumentNullException.ThrowIfNull(scenario);
        ArgumentNullException.ThrowIfNull(profiles);
        ArgumentNullException.ThrowIfNull(originNodeIds);

        if (network.Zone.Id != scenario.ZoneId)
        {
            throw new ArgumentException(
                "Scenario and network must belong to the same zone.");
        }

        var validNodes = network.Nodes
            .Select(x => x.Id)
            .ToHashSet();

        var validSegments = network.Segments
            .Select(x => x.Id)
            .ToHashSet();

        var origins = originNodeIds.Distinct().ToArray();

        if (origins.Length == 0 ||
            origins.Any(id => !validNodes.Contains(id)))
        {
            throw new ArgumentException(
                "Valid origin nodes are required.");
        }

        if (profiles.Count == 0 ||
            profiles.Select(x => x.Id).Distinct().Count()
                != profiles.Count)
        {
            throw new ArgumentException(
                "Unique mobility profiles are required.");
        }

        if (scenario.Interventions
            .SelectMany(x => x.BlockedSegmentIds)
            .Any(id => !validSegments.Contains(id)))
        {
            throw new ArgumentException(
                "Scenario contains unknown pedestrian segments.");
        }

        var days = scenario.EndDate.DayNumber -
                   scenario.StartDate.DayNumber;

        if (days > 90)
        {
            throw new ArgumentException(
                "Maximum simulation horizon is 90 days.");
        }

        var results = new List<DailySimulationResult>();

        foreach (var profile in profiles)
        {
            var baseline = new Dictionary<
                (Guid OriginId, Guid DestinationId),
                RouteResult>();

            foreach (var originId in origins)
            {
                foreach (var destination in network.Destinations)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (originId == destination.NodeId)
                    {
                        continue;
                    }

                    baseline[(originId, destination.Id)] =
                        _pathfinder.FindRoute(
                            network,
                            originId,
                            destination.NodeId,
                            profile, analysisMode: analysisMode);
                }
            }

            for (int offset = 0; offset < days; offset++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var date = scenario.StartDate.AddDays(offset);

                var blocked = scenario.GetBlockedSegments(date);

                var impacts = new List<RouteImpact>();

                foreach (var originId in origins)
                {
                    foreach (var destination in network.Destinations)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        if (originId == destination.NodeId)
                        {
                            continue;
                        }

                        var before =
                            baseline[(originId, destination.Id)];

                        var after = blocked.Count == 0
                            ? before
                            : _pathfinder.FindRoute(
                                network,
                                originId,
                                destination.NodeId,
                                profile,
                                blocked, analysisMode);

                        impacts.Add(new RouteImpact(
                            originId,
                            destination.Id,
                            destination.NodeId,
                            destination.Name,
                            destination.IsEssential,
                            before,
                            after));
                    }
                }

                var indicator = CalculateIndicator(impacts);

                var essentialIndicator = CalculateIndicator(
                    impacts.Where(x => x.IsEssential));

                results.Add(new DailySimulationResult(
                    date,
                    profile.Id,
                    profile.Name,
                    blocked.ToArray(),
                    indicator,
                    essentialIndicator,
                    impacts.AsReadOnly()));
            }
        }

        return new ScenarioSimulationResult(
            scenario.Id,
            scenario.ZoneId,
            scenario.StartDate,
            scenario.EndDate,
            results.AsReadOnly(), analysisMode.ToString());
    }

    private static AccessibilityIndicator CalculateIndicator(
        IEnumerable<RouteImpact> impacts)
    {
        var reachable = impacts
            .Where(x => x.BaselineRoute.IsReachable)
            .ToArray();

        return new AccessibilityIndicator(
            reachable.Length,
            reachable.Count(x => x.ImpactedRoute.IsReachable));
    }
}


