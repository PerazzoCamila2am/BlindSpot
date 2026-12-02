using BlindSpot.Domain.Entities;
using Xunit;

namespace BlindSpot.Domain.Tests.Entities;

public sealed class UrbanZoneTests
{
    [Fact]
    public void Should_Create_Valid_Urban_Zone()
    {
        var zone = new UrbanZone(
            "Rosario Centro",
            "Rosario",
            "Argentina");

        Assert.NotEqual(Guid.Empty, zone.Id);
        Assert.Equal("Rosario Centro", zone.Name);
        Assert.Equal("Rosario", zone.City);
        Assert.Equal("Argentina", zone.Country);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Should_Reject_Invalid_Name(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new UrbanZone(
                name!,
                "Rosario",
                "Argentina"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Should_Reject_Invalid_City(string? city)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new UrbanZone(
                "Centro",
                city!,
                "Argentina"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Should_Reject_Invalid_Country(string? country)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new UrbanZone(
                "Centro",
                "Rosario",
                country!));
    }

    [Fact]
    public void Different_Zones_Should_Have_Different_Identifiers()
    {
        var first = new UrbanZone(
            "Centro",
            "Rosario",
            "Argentina");

        var second = new UrbanZone(
            "Centro",
            "Rosario",
            "Argentina");

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Should_Trim_Text_Values()
    {
        var zone = new UrbanZone(
            " Centro ",
            " Rosario ",
            " Argentina ");

        Assert.Equal("Centro", zone.Name);
        Assert.Equal("Rosario", zone.City);
        Assert.Equal("Argentina", zone.Country);
    }
}
