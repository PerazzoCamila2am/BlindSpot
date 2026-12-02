using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Domain.Entities;
using BlindSpot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlindSpot.Infrastructure.Repositories;

public sealed class ScenarioRepository : IScenarioRepository
{
    private readonly BlindSpotDbContext _context;

    public ScenarioRepository(BlindSpotDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        Scenario scenario,
        CancellationToken cancellationToken)
    {
        _context.Scenarios.Add(scenario);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Scenario?> GetByIdAsync(
        Guid scenarioId,
        CancellationToken cancellationToken)
    {
        return await _context.Scenarios
            .AsNoTracking()
            .Include(x => x.Interventions)
            .SingleOrDefaultAsync(
                x => x.Id == scenarioId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Scenario>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Scenarios
            .AsNoTracking()
            .Include(x => x.Interventions)
            .OrderByDescending(x => x.StartDate)
            .ThenBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }
}
