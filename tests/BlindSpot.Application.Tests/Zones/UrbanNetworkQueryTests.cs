using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Application.Features.Zones.Queries;
using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Application.Tests.Zones;

public sealed class UrbanNetworkQueryTests
{
    [Fact]
    public async Task Should_Return_Available_Zones()
    {
        var repository = new TestRepository();

        var handler = new GetZonesQueryHandler(repository);

        var result = await handler.Handle(
            new GetZonesQuery(),
            CancellationToken.None);

        var zone = Assert.Single(result);

        Assert.Equal("Centro", zone.Name);
        Assert.Equal("Rosario", zone.City);
    }

    [Fact]
    public async Task Should_Return_Network()
    {
        var repository = new TestRepository();

        var handler = new GetNetworkQueryHandler(repository);

        var result = await handler.Handle(
            new GetNetworkQuery(repository.Network.Zone.Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Nodes.Count);
        Assert.Single(result.Value.Segments);
        Assert.Single(result.Value.Destinations);
    }

    [Fact]
    public async Task Should_Return_Not_Found_For_Unknown_Zone()
    {
        var repository = new TestRepository();

        var handler = new GetNetworkQueryHandler(repository);

        var result = await handler.Handle(
            new GetNetworkQuery(Guid.NewGuid()),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("ZONE_NOT_FOUND", result.Error.Code);
    }

    [Fact]
    public void Should_Reject_Empty_Zone_Identifier()
    {
        var validator = new GetNetworkQueryValidator();

        var result = validator.Validate(
            new GetNetworkQuery(Guid.Empty));

        Assert.False(result.IsValid);
    }

    private sealed class TestRepository
        : IUrbanNetworkRepository
    {
        public PedestrianNetwork Network { get; }

        public TestRepository()
        {
            var zone = new UrbanZone(
                "Centro", "Rosario", "Argentina");

            Network = new PedestrianNetwork(zone);

            var a = new PedestrianNode(
                zone.Id, new GeoCoordinate(0, 0));

            var b = new PedestrianNode(
                zone.Id, new GeoCoordinate(0, 1));

            Network.AddNode(a);
            Network.AddNode(b);

            Network.AddSegment(new PedestrianSegment(
                a, b, 100,
                SegmentType.Sidewalk,
                new AccessibilityAttributes()));

            Network.AddDestination(new Destination(
                b, "Hospital", DestinationType.Hospital));
        }

        public Task<IReadOnlyList<UrbanZone>> GetZonesAsync(
            CancellationToken cancellationToken)
        {
            IReadOnlyList<UrbanZone> zones =
                new[] { Network.Zone };

            return Task.FromResult(zones);
        }

        public Task<PedestrianNetwork?> GetNetworkAsync(
            Guid zoneId,
            CancellationToken cancellationToken)
        {
            return Task.FromResult<PedestrianNetwork?>(
                zoneId == Network.Zone.Id
                    ? Network
                    : null);
        }

        public Task<IReadOnlyList<AccessibilityProfile>>
            GetProfilesAsync(
                CancellationToken cancellationToken)
        {
            IReadOnlyList<AccessibilityProfile> profiles =
                Array.Empty<AccessibilityProfile>();

            return Task.FromResult(profiles);
        }
    }
}
