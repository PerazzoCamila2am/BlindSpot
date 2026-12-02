using System.Globalization;
using System.Xml.Linq;

namespace BlindSpot.Infrastructure.Geospatial;

public sealed record OsmNode(
    long Id,
    double Latitude,
    double Longitude,
    IReadOnlyDictionary<string, string> Tags);

public sealed record OsmWay(
    long Id,
    IReadOnlyList<long> NodeIds,
    IReadOnlyDictionary<string, string> Tags);

public sealed record OsmDataset(
    IReadOnlyDictionary<long, OsmNode> Nodes,
    IReadOnlyList<OsmWay> Ways);

public static class OsmReader
{
    public static OsmDataset Read(string path)
    {
        var document = XDocument.Load(path);

        var root = document.Root
            ?? throw new InvalidOperationException(
                "Invalid OSM document.");

        var nodes = root.Elements("node")
            .Select(element => new OsmNode(
                (long)element.Attribute("id")!,
                ParseDouble(element, "lat"),
                ParseDouble(element, "lon"),
                ReadTags(element)))
            .ToDictionary(node => node.Id);

        var ways = root.Elements("way")
            .Select(element => new OsmWay(
                (long)element.Attribute("id")!,
                element.Elements("nd")
                    .Select(node =>
                        (long)node.Attribute("ref")!)
                    .ToArray(),
                ReadTags(element)))
            .ToArray();

        return new OsmDataset(nodes, ways);
    }

    private static double ParseDouble(
        XElement element,
        string attribute)
    {
        return double.Parse(
            element.Attribute(attribute)!.Value,
            CultureInfo.InvariantCulture);
    }

    private static IReadOnlyDictionary<string, string>
        ReadTags(XElement element)
    {
        return element.Elements("tag")
            .ToDictionary(
                tag => tag.Attribute("k")!.Value,
                tag => tag.Attribute("v")!.Value);
    }
}
