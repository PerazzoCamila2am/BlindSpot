namespace BlindSpot.Infrastructure.Geospatial;

public enum OsmConnectionKind
{
    Excluded,
    Pedestrian,
    Crossing,
    Sidewalk,
    Stairs,
    EstimatedSidewalk
}

public static class OsmWayClassifier
{
    public static OsmConnectionKind Classify(OsmWay way)
    {
        var tags = way.Tags;

        var highway = tags.GetValueOrDefault("highway", "");

        var foot = tags.GetValueOrDefault("foot", "");

        var access = tags.GetValueOrDefault("access", "");

        var footway = tags.GetValueOrDefault("footway", "");

        var sidewalk = tags.GetValueOrDefault("sidewalk", "");

        if (foot is "no" or "private")
        {
            return OsmConnectionKind.Excluded;
        }

        if (access is "no" or "private" &&
            foot is not ("yes" or "designated" or "permissive"))
        {
            return OsmConnectionKind.Excluded;
        }

        if (highway == "footway")
        {
            return footway switch
            {
                "crossing" => OsmConnectionKind.Crossing,
                "sidewalk" => OsmConnectionKind.Sidewalk,
                _ => OsmConnectionKind.Pedestrian
            };
        }

        if (highway is "pedestrian" or "living_street")
        {
            return OsmConnectionKind.Pedestrian;
        }

        if (highway == "steps")
        {
            return OsmConnectionKind.Stairs;
        }

        if (highway == "path" &&
            foot is "yes" or "designated")
        {
            return OsmConnectionKind.Pedestrian;
        }

        if (highway is "residential" or "secondary"
            or "tertiary" or "service")
        {
            if (sidewalk is "both" or "left" or "right" or "yes")
            {
                return OsmConnectionKind.EstimatedSidewalk;
            }
        }

        return OsmConnectionKind.Excluded;
    }
}
