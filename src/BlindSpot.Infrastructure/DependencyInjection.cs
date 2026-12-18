using BlindSpot.Infrastructure.Geospatial;
using BlindSpot.Infrastructure.Optimization;
using BlindSpot.Application.Abstractions.Optimization;
using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Infrastructure.Persistence;
using BlindSpot.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BlindSpot.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            connectionString);

        services.AddDbContext<BlindSpotDbContext>(
            options => options.UseNpgsql(connectionString));

        services.AddScoped<
            IUrbanNetworkRepository,
            UrbanNetworkRepository>();

        services.AddScoped<DatabaseSeeder>();

        services.AddScoped<IScenarioRepository, ScenarioRepository>();

        services.AddScoped<IScheduleOptimizer, CpSatScheduleOptimizer>();

        services.AddScoped<OsmNetworkImporter>();
        services.AddScoped<OsmAccessibilityUpdater>();
        services.AddScoped<OsmDestinationUpdater>();
        services.AddScoped<MunicipalDestinationImporter>();
        services.AddScoped<TransportDestinationImporter>();
        services.AddScoped<DemonstrationScenarioSeeder>();

        return services;
    }
}
