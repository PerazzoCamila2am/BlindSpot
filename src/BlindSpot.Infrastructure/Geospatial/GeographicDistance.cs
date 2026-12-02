namespace BlindSpot.Infrastructure.Geospatial;

public static class GeographicDistance
{
    private const double EarthRadiusMeters = 6371000;

    public static double Calculate(
        double latitudeA,
        double longitudeA,
        double latitudeB,
        double longitudeB)
    {
        double latA = ToRadians(latitudeA);
        double latB = ToRadians(latitudeB);

        double deltaLat =
            ToRadians(latitudeB - latitudeA);

        double deltaLon =
            ToRadians(longitudeB - longitudeA);

        double a =
            Math.Pow(Math.Sin(deltaLat / 2), 2) +
            Math.Cos(latA) *
            Math.Cos(latB) *
            Math.Pow(Math.Sin(deltaLon / 2), 2);

        a = Math.Clamp(a, 0, 1);

        double c = 2 * Math.Atan2(
            Math.Sqrt(a),
            Math.Sqrt(1 - a));

        return EarthRadiusMeters * c;
    }

    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }
}
