using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace BlindSpot.Integration.Tests.Http;

public sealed class AuthorizationTests
{
    [Theory]
    [InlineData("/api/scenarios")]
    [InlineData("/api/scenarios/{id}/simulate")]
    [InlineData("/api/scenarios/{id}/optimize")]
    [InlineData("/api/zones/{id}/critical-segments")]
    public async Task ViewerCannotExecutePlanningOperations(
        string path)
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();

        await TestAuthentication.AuthenticateAsync(
            client, "test-viewer");

        path = path.Replace(
            "{id}", Guid.NewGuid().ToString());

        using var response = await client.PostAsJsonAsync(
            path, new { });

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Theory]
    [InlineData("test-admin")]
    [InlineData("test-planner")]
    public async Task PlanningRolesCanReachScenarioValidation(
        string username)
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();

        await TestAuthentication.AuthenticateAsync(
            client, username);

        using var response = await client.PostAsJsonAsync(
            "/api/scenarios",
            new
            {
                zoneId = Guid.Empty,
                name = "",
                startDate = "2027-01-01",
                endDate = "2027-01-01",
                interventions = Array.Empty<object>()
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
}
