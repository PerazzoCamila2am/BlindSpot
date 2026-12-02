using BlindSpot.Domain.Entities;

namespace BlindSpot.Application.Abstractions.Persistence;

public interface IUrbanNetworkRepository
{
    Task<IReadOnlyList<UrbanZone>> GetZonesAsync(
        CancellationToken cancellationToken);

    Task<PedestrianNetwork?> GetNetworkAsync(
        Guid zoneId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<AccessibilityProfile>> GetProfilesAsync(
        CancellationToken cancellationToken);
}
