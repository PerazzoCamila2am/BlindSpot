using BlindSpot.Infrastructure.Geospatial;
using BlindSpot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlindSpot.Presentation;

public static class DatabaseInitialization
{
    public static async Task InitializeAsync(
        WebApplication app)
    {
        if (!app.Configuration.GetValue<bool>("ApplyMigrations"))
        {
            return;
        }

        using var scope = app.Services.CreateScope();

        var database = scope.ServiceProvider
            .GetRequiredService<BlindSpotDbContext>();

        await database.Database.MigrateAsync();

        if (app.Configuration.GetValue<bool>("InitializeDemoData"))
        {
            var seeder = scope.ServiceProvider
                .GetRequiredService<DatabaseSeeder>();

            await seeder.SeedAsync();
        }

        var osmPath =
            app.Configuration["InitializeOsmPath"];

        if (!string.IsNullOrWhiteSpace(osmPath))
        {
            if (!File.Exists(osmPath))
            {
                throw new FileNotFoundException(
                    "OSM initialization file was not found.",
                    osmPath);
            }

            var importer = scope.ServiceProvider
                .GetRequiredService<OsmNetworkImporter>();

            await importer.ImportAsync(osmPath);

            var transportImporter = scope.ServiceProvider
                .GetRequiredService<TransportDestinationImporter>();

            await transportImporter.ImportAsync(osmPath);
        }

        var municipalPath =
            app.Configuration["InitializeMunicipalPath"];

        if (!string.IsNullOrWhiteSpace(municipalPath))
        {
            var municipalImporter = scope.ServiceProvider
                .GetRequiredService<MunicipalDestinationImporter>();

            await municipalImporter.ImportAsync(municipalPath);
        }

        var demonstrationSeeder = scope.ServiceProvider
            .GetRequiredService<DemonstrationScenarioSeeder>();

        await demonstrationSeeder.SeedAsync();

        app.Logger.LogInformation(
            "BlindSpot database initialization completed.");
    }
}
