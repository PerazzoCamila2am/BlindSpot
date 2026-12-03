
using BlindSpot.Presentation.Security;
using BlindSpot.Infrastructure.Health;
using BlindSpot.Infrastructure.Geospatial;
using BlindSpot.Application;
using BlindSpot.Infrastructure;
using BlindSpot.Infrastructure.Persistence;
using BlindSpot.Presentation.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddBlindSpotSecurity();

builder.Services.AddBlindSpotAuthentication(
    builder.Configuration);

builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;

    options.Limits.MaxRequestBodySize = 1024 * 1024;
});

builder.Services.AddOpenApi();

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("postgresql", timeout: TimeSpan.FromSeconds(5));

builder.Services.AddApplication();

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

builder.Services.AddInfrastructure(connectionString);

var app = builder.Build();

await BlindSpot.Presentation.DatabaseInitialization.InitializeAsync(app);

app.UseExceptionHandler();

app.UseStatusCodePages();

app.UseMiddleware<SecurityHeadersMiddleware>();

app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "BlindSpot API v1");

        options.RoutePrefix = "swagger";

        options.DocumentTitle = "BlindSpot API Documentation";
    });

    if (app.Configuration.GetValue<bool>("SeedDemoData"))
    {
        using var scope = app.Services.CreateScope();

        var seeder = scope.ServiceProvider
            .GetRequiredService<DatabaseSeeder>();

        await seeder.SeedAsync();
    }
}

app.MapHealthChecks("/health");

app.MapControllers().RequireAuthorization();

if (app.Environment.IsDevelopment())
{
    var osmPath = app.Configuration["ImportOsmPath"];

    if (!string.IsNullOrWhiteSpace(osmPath))
    {
        using var scope = app.Services.CreateScope();

        var importer = scope.ServiceProvider
            .GetRequiredService<OsmNetworkImporter>();

        await importer.ImportAsync(osmPath);
    }
}

if (app.Environment.IsDevelopment())
{
    var refreshPath = app.Configuration["RefreshOsmPath"];

    if (!string.IsNullOrWhiteSpace(refreshPath))
    {
        using var scope = app.Services.CreateScope();

        var updater = scope.ServiceProvider
            .GetRequiredService<OsmAccessibilityUpdater>();

        await updater.UpdateAsync(refreshPath);

        var destinationUpdater = scope.ServiceProvider
            .GetRequiredService<OsmDestinationUpdater>();

        await destinationUpdater.UpdateAsync(refreshPath);
    }
}

app.Run();

public partial class Program
{
}









