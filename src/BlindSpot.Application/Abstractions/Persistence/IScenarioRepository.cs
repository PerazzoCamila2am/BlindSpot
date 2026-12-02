using BlindSpot.Domain.Entities;

namespace BlindSpot.Application.Abstractions.Persistence;

public interface IScenarioRepository
{
    Task AddAsync(
        Scenario scenario,
        CancellationToken cancellationToken);

    Task<Scenario?> GetByIdAsync(
        Guid scenarioId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Scenario>> GetAllAsync(
        CancellationToken cancellationToken);
}
