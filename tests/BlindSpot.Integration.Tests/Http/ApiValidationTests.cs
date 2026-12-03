using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace BlindSpot.Integration.Tests.Http;

public sealed class ApiValidationTests
{
    [Fact]
    public async Task InvalidScenarioReturnsBadRequest()
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();
        await TestAuthentication.AuthenticateAsync(client);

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

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        Assert.True(
            document.RootElement.TryGetProperty(
                "errors",
                out _));
    }

    [Fact]
    public async Task InvalidGuidReturnsBadRequest()
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();
        await TestAuthentication.AuthenticateAsync(client);

        using var response = await client.GetAsync(
            "/api/zones/not-a-guid/network");

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task UnknownEndpointReturnsNotFound()
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();
        await TestAuthentication.AuthenticateAsync(client);

        using var response = await client.GetAsync(
            "/api/nonexistent");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Fact]
    public async Task InvalidAnalysisModeReturnsBadRequest()
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();
        await TestAuthentication.AuthenticateAsync(client);

        var scenarioId = Guid.NewGuid();

        using var response = await client.PostAsJsonAsync(
            $"/api/scenarios/{scenarioId}/simulate",
            new
            {
                profileIds = new[] { Guid.NewGuid() },
                originNodeIds = new[] { Guid.NewGuid() },
                analysisMode = "InvalidMode"
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
}

