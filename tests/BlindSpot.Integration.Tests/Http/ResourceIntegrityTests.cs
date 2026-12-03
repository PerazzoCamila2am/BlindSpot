using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace BlindSpot.Integration.Tests.Http;

public sealed class ResourceIntegrityTests
{
    [Fact]
    public async Task MissingResourcesReturnNotFound()
    {
        using var factory = new DatabaseApiFactory();

        try
        {
            await factory.InitializeDatabaseAsync();

            using var client = factory.CreateClient();
            await TestAuthentication.AuthenticateAsync(client);

            using var zone = await client.GetAsync(
                $"/api/zones/{Guid.NewGuid()}/network");

            Assert.Equal(
                HttpStatusCode.NotFound,
                zone.StatusCode);

            using var scenario = await client.GetAsync(
                $"/api/scenarios/{Guid.NewGuid()}");

            Assert.Equal(
                HttpStatusCode.NotFound,
                scenario.StatusCode);

            using var simulation = await client.PostAsJsonAsync(
                $"/api/scenarios/{Guid.NewGuid()}/simulate",
                new
                {
                    profileIds = new[] { Guid.NewGuid() },
                    originNodeIds = new[] { Guid.NewGuid() },
                    analysisMode = "Verified"
                });

            Assert.Equal(
                HttpStatusCode.NotFound,
                simulation.StatusCode);
        }
        finally
        {
            await factory.DeleteDatabaseAsync();
        }
    }
}

