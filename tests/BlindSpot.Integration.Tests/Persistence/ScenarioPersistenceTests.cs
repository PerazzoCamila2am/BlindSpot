using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Infrastructure.Persistence;
using BlindSpot.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BlindSpot.Integration.Tests.Persistence;

public sealed class ScenarioPersistenceTests
{
    [Fact]
    public async Task Should_Persist_And_Retrieve_Scenario()
    {
        var connectionString =
            Environment.GetEnvironmentVariable(
                "BLINDSPOT_TEST_CONNECTION")
            ?? throw new InvalidOperationException(
                "Test database connection is required.");

        var builder =
            new Npgsql.NpgsqlConnectionStringBuilder(
                connectionString);

        builder.Database =
            $"blindspot_test_{Guid.NewGuid():N}";

        var options =
            new DbContextOptionsBuilder<BlindSpotDbContext>()
                .UseNpgsql(builder.ConnectionString)
                .Options;

        await using var context =
            new BlindSpotDbContext(options);

        try
        {
            await context.Database.MigrateAsync();

            await new DatabaseSeeder(context).SeedAsync();

            var zone = await context.UrbanZones.FirstAsync();

            var segment = await context.PedestrianSegments
                .FirstAsync(x => x.ZoneId == zone.Id);

            var start = new DateOnly(2027, 1, 1);

            var scenario = new Scenario(
                zone.Id,
                "Integration test",
                start,
                start.AddDays(7));

            scenario.AddIntervention(
                new UrbanIntervention(
                    scenario.Id,
                    "Test work",
                    InterventionType.SidewalkRepair,
                    start,
                    3,
                    new[] { segment.Id }));

            var repository =
                new ScenarioRepository(context);

            await repository.AddAsync(
                scenario,
                CancellationToken.None);

            context.ChangeTracker.Clear();

            var saved = await repository.GetByIdAsync(
                scenario.Id,
                CancellationToken.None);

            Assert.NotNull(saved);

            Assert.Equal(scenario.Name, saved.Name);
            Assert.Equal(zone.Id, saved.ZoneId);

            var intervention =
                Assert.Single(saved.Interventions);

            Assert.Equal(3, intervention.DurationDays);

            Assert.Contains(
                segment.Id,
                intervention.BlockedSegmentIds);

            Assert.Contains(
                segment.Id,
                saved.GetBlockedSegments(start));

            Assert.Empty(
                saved.GetBlockedSegments(start.AddDays(3)));

            var all = await repository.GetAllAsync(
                CancellationToken.None);

            Assert.Single(all);
        }
        finally
        {
            await context.Database.EnsureDeletedAsync();
        }
    }
}
