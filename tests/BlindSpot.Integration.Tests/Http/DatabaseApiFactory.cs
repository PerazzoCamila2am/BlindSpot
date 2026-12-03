using BlindSpot.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace BlindSpot.Integration.Tests.Http;

public sealed class DatabaseApiFactory
    : WebApplicationFactory<Program>
{
    private readonly string _connectionString;

    public DatabaseApiFactory()
    {
        var connection = Environment.GetEnvironmentVariable(
            "BLINDSPOT_TEST_CONNECTION")
            ?? throw new InvalidOperationException(
                "BLINDSPOT_TEST_CONNECTION is required.");

        var builder = new NpgsqlConnectionStringBuilder(connection)
        {
            Database = $"blindspot_http_{Guid.NewGuid():N}",
            Pooling = false
        };

        _connectionString = builder.ConnectionString;
    }

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        TestAuthentication.Configure(builder);

        builder.UseSetting(
            "ConnectionStrings:DefaultConnection",
            _connectionString);

        builder.UseSetting("SeedDemoData", "false");
        builder.UseSetting("ImportOsmPath", "");
        builder.UseSetting("RefreshOsmPath", "");
    }

    public async Task InitializeDatabaseAsync()
    {
        using var scope = Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BlindSpotDbContext>();

        await context.Database.MigrateAsync();

        var seeder = scope.ServiceProvider
            .GetRequiredService<DatabaseSeeder>();

        await seeder.SeedAsync();
    }

    public async Task DeleteDatabaseAsync()
    {
        using var scope = Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BlindSpotDbContext>();

        await context.Database.EnsureDeletedAsync();
    }
}

