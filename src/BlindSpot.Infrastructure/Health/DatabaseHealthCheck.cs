using BlindSpot.Infrastructure.Persistence;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace BlindSpot.Infrastructure.Health;

public sealed class DatabaseHealthCheck(
    IServiceScopeFactory scopeFactory) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var scope =
                scopeFactory.CreateAsyncScope();

            var database = scope.ServiceProvider
                .GetRequiredService<BlindSpotDbContext>();

            var connected = await database.Database
                .CanConnectAsync(cancellationToken);

            return connected
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy(
                    "PostgreSQL is unavailable.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return HealthCheckResult.Unhealthy(
                "Database connectivity check failed.");
        }
    }
}
