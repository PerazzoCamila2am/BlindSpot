namespace BlindSpot.Domain.Entities;

public sealed class UrbanZone
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string City { get; private set; }

    public string Country { get; private set; }

    public UrbanZone(string name, string city, string country)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(city);
        ArgumentException.ThrowIfNullOrWhiteSpace(country);

        Id = Guid.NewGuid();

        Name = name.Trim();
        City = city.Trim();
        Country = country.Trim();
    }
}
