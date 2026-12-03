using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BlindSpot.Integration.Tests.Http;

public sealed class BlindSpotApiFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        TestAuthentication.Configure(builder);

        builder.UseSetting(
            "ConnectionStrings:DefaultConnection",
            Environment.GetEnvironmentVariable(
                "BLINDSPOT_TEST_CONNECTION")
            ?? "Host=127.0.0.1;Port=1;Database=blindspot_tests;Username=test;Password=test");

        builder.UseSetting("SeedDemoData", "false");

        builder.UseSetting("ImportOsmPath", "");

        builder.UseSetting("RefreshOsmPath", "");
    }
}

