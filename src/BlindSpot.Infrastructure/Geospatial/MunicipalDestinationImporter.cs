using System.Text.Json;
using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BlindSpot.Infrastructure.Geospatial;

public sealed class MunicipalDestinationImporter(
    BlindSpotDbContext context,
    ILogger<MunicipalDestinationImporter> logger)
{
    private sealed record MunicipalPlace(
        long Id,
        string Nombre,
        double Latitud,
        double Longitud);

    public async Task ImportAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        await using var stream = File.OpenRead(path);

        var places = await JsonSerializer.DeserializeAsync<List<MunicipalPlace>>(
            stream,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            },
            cancellationToken)
            ?? throw new InvalidOperationException(
                "Invalid municipal dataset.");

        var zone = await context.UrbanZones.SingleOrDefaultAsync(
            x => x.Name == "Rosario Centro - OpenStreetMap V2",
            cancellationToken);

        if (zone is null)
            return;

        var nodes = await context.PedestrianNodes
            .Where(x => x.ZoneId == zone.Id)
            .ToListAsync(cancellationToken);

        var destinations = await context.Destinations
            .Where(x => x.ZoneId == zone.Id)
            .ToListAsync(cancellationToken);

        var names = destinations
            .Select(x => x.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        int added = 0;

        foreach (var place in places)
        {
            if (!double.IsFinite(place.Latitud) ||
                !double.IsFinite(place.Longitud) ||
                place.Latitud < -32.9490 ||
                place.Latitud > -32.9460 ||
                place.Longitud < -60.6430 ||
                place.Longitud > -60.6380)
                continue;

            if (string.IsNullOrWhiteSpace(place.Nombre))
                continue;

            if (place.Id == 1706 &&
                names.Contains("Teatro La Comedia"))
                continue;

            if (names.Contains(place.Nombre))
                continue;

            DestinationType? type = place.Id switch
            {
                2082 => DestinationType.Recreational,
                2908 => DestinationType.GovernmentOffice,
                3718 => DestinationType.Commercial,
                146 => DestinationType.Other,
                1706 => DestinationType.Recreational,
                _ => null
            };

            if (type is null)
                continue;

            var nearest = nodes
                .Select(node => new
                {
                    Node = node,
                    Distance = GeographicDistance.Calculate(
                        node.Coordinate.Latitude,
                        node.Coordinate.Longitude,
                        place.Latitud,
                        place.Longitud)
                })
                .OrderBy(x => x.Distance)
                .FirstOrDefault();

            if (nearest is null || nearest.Distance > 40)
                continue;

            var destination = new Destination(
                nearest.Node,
                place.Nombre,
                type.Value,
                false);

            destination.SetGeographicLocation(
                place.Latitud,
                place.Longitud,
                null);

            context.Destinations.Add(destination);

            names.Add(place.Nombre);

            added++;
        }

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Municipal destination import completed. Added: {Added}",
            added);
    }
}
