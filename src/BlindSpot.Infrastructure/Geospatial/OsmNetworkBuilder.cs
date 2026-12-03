using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.ValueObjects;

namespace BlindSpot.Infrastructure.Geospatial;

public sealed class OsmNetworkBuilder
{
    public PedestrianNetwork Build(OsmDataset dataset)
    {
        var zone = new UrbanZone(
            "Rosario Centro - OpenStreetMap V2",
            "Rosario",
            "Argentina");

        var network = new PedestrianNetwork(zone);

        var nodes = new Dictionary<long, PedestrianNode>();

        var connections = new HashSet<(long, long, SegmentType)>();

        foreach (var way in dataset.Ways)
        {
            var kind = OsmWayClassifier.Classify(way);

            if (kind == OsmConnectionKind.Excluded)
            {
                continue;
            }

            var type = kind switch
            {
                OsmConnectionKind.Crossing =>
                    SegmentType.PedestrianCrossing,

                OsmConnectionKind.Sidewalk or OsmConnectionKind.EstimatedSidewalk =>
                    SegmentType.Sidewalk,

                OsmConnectionKind.Stairs =>
                    SegmentType.Stairs,

                _ => SegmentType.PedestrianPath
            };

            for (int index = 0;
                index < way.NodeIds.Count - 1;
                index++)
            {
                var fromId = way.NodeIds[index];
                var toId = way.NodeIds[index + 1];

                if (fromId == toId)
                {
                    continue;
                }

                if (!dataset.Nodes.TryGetValue(fromId, out var from)
                    || !dataset.Nodes.TryGetValue(toId, out var to))
                {
                    continue;
                }

                var distance = GeographicDistance.Calculate(
                    from.Latitude,
                    from.Longitude,
                    to.Latitude,
                    to.Longitude);

                if (distance < 0.1)
                {
                    continue;
                }

                var key = (
                    Math.Min(fromId, toId),
                    Math.Max(fromId, toId),
                    type);

                if (!connections.Add(key))
                {
                    continue;
                }

                var fromNode = GetNode(from);
                var toNode = GetNode(to);

                var segment = new PedestrianSegment(
                    fromNode,
                    toNode,
                    distance,
                    type,
                    kind == OsmConnectionKind.EstimatedSidewalk
                        ? new AccessibilityAttributes()
                        : OsmAccessibilityMapper.Map(way.Tags),
                    VerificationStatus.Unverified);

                segment.SetGeographicMetadata(
                    way.Tags.GetValueOrDefault("name"),
                    way.Id,
                    kind == OsmConnectionKind.EstimatedSidewalk);

                network.AddSegment(segment);
            }
        }

        foreach (var osmNode in dataset.Nodes.Values)
        {
            var candidateAmenity =
                osmNode.Tags.GetValueOrDefault("amenity", "");

            if (candidateAmenity is not (
                "pharmacy" or "hospital" or "clinic"
                or "school" or "bank" or "theatre"))
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(
                osmNode.Tags.GetValueOrDefault("name")))
            {
                continue;
            }
            var nearest = nodes.Values
                .Select(candidate => new
                {
                    Node = candidate,
                    Distance = GeographicDistance.Calculate(
                        candidate.Coordinate.Latitude,
                        candidate.Coordinate.Longitude,
                        osmNode.Latitude,
                        osmNode.Longitude)
                })
                .OrderBy(candidate => candidate.Distance)
                .FirstOrDefault();

            if (nearest is null || nearest.Distance > 40)
            {
                continue;
            }

            var node = nearest.Node;

            var name = osmNode.Tags.GetValueOrDefault("name", "");
            var amenity = osmNode.Tags.GetValueOrDefault("amenity", "");

            if (string.IsNullOrWhiteSpace(name))
            {
                continue;
            }

            DestinationType? type = amenity switch
            {
                "pharmacy" => DestinationType.Pharmacy,
                "hospital" => DestinationType.Hospital,
                "clinic" => DestinationType.HealthCenter,
                "school" => DestinationType.School,
                "bank" => DestinationType.Commercial,
                "theatre" => DestinationType.Recreational,
                _ => null
            };

            if (type is null)
            {
                continue;
            }

            var destination = new Destination(
                node,
                name,
                type.Value,
                amenity is "pharmacy" or "hospital" or "clinic");

            destination.SetGeographicLocation(
                osmNode.Latitude,
                osmNode.Longitude,
                osmNode.Id);

            network.AddDestination(destination);
        }

        return network;

        PedestrianNode GetNode(OsmNode osmNode)
        {
            if (nodes.TryGetValue(osmNode.Id, out var existing))
            {
                return existing;
            }

            var node = new PedestrianNode(
                zone.Id,
                new GeoCoordinate(
                    osmNode.Latitude,
                    osmNode.Longitude));

            nodes.Add(osmNode.Id, node);

            network.AddNode(node);

            return node;
        }
    }
}







