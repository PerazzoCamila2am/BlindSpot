using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace BlindSpot.Integration.Tests.Http;

public sealed class BusinessWorkflowTests
{
    [Fact]
    public async Task CompleteScenarioWorkflowShouldSucceed()
    {
        using var factory = new DatabaseApiFactory();

        try
        {
            await factory.InitializeDatabaseAsync();

            using var client = factory.CreateClient();
            await TestAuthentication.AuthenticateAsync(client);

            using var zones = await GetJson(
                client, "/api/zones");

            var zone = zones.RootElement
                .EnumerateArray().Single();

            var zoneId = zone.GetProperty("id").GetGuid();

            using var network = await GetJson(
                client, $"/api/zones/{zoneId}/network");

            var nodes = network.RootElement
                .GetProperty("nodes")
                .EnumerateArray()
                .ToArray();

            var segments = network.RootElement
                .GetProperty("segments")
                .EnumerateArray()
                .ToArray();

            var destinations = network.RootElement
                .GetProperty("destinations");

            Assert.Equal(4, nodes.Length);
            Assert.Equal(5, segments.Length);
            Assert.Equal(3, destinations.GetArrayLength());

            using var profiles = await GetJson(
                client, "/api/profiles");

            var profileIds = profiles.RootElement
                .EnumerateArray()
                .Select(profile =>
                    profile.GetProperty("id").GetGuid())
                .ToArray();

            Assert.Equal(3, profileIds.Length);

            var originIds = nodes
                .Select(node =>
                    node.GetProperty("id").GetGuid())
                .ToArray();

            var blockedSegments = segments
                .Where(segment =>
                    segment.GetProperty("verificationStatus")
                        .GetString() == "Verified")
                .Take(2)
                .Select(segment =>
                    segment.GetProperty("id").GetGuid())
                .ToArray();

            Assert.Equal(2, blockedSegments.Length);

            using var creation = await client.PostAsJsonAsync(
                "/api/scenarios",
                new
                {
                    zoneId,
                    name = "HTTP integration scenario",
                    startDate = "2027-01-01",
                    endDate = "2027-01-08",
                    interventions = new[]
                    {
                        new
                        {
                            name = "Sidewalk repair A",
                            type = "SidewalkRepair",
                            startDate = "2027-01-02",
                            durationDays = 2,
                            blockedSegmentIds =
                                new[] { blockedSegments[0] }
                        },
                        new
                        {
                            name = "Sidewalk repair B",
                            type = "SidewalkRepair",
                            startDate = "2027-01-02",
                            durationDays = 2,
                            blockedSegmentIds =
                                new[] { blockedSegments[1] }
                        }
                    }
                });

            Assert.Equal(
                HttpStatusCode.Created,
                creation.StatusCode);

            using var created = JsonDocument.Parse(
                await creation.Content.ReadAsStringAsync());

            var scenarioId = created.RootElement
                .GetProperty("id").GetGuid();

            using var saved = await GetJson(
                client, $"/api/scenarios/{scenarioId}");

            Assert.Equal(
                scenarioId,
                saved.RootElement.GetProperty("id").GetGuid());

            using var simulation = await client.PostAsJsonAsync(
                $"/api/scenarios/{scenarioId}/simulate",
                new
                {
                    profileIds,
                    originNodeIds = originIds,
                    analysisMode = "Verified"
                });

            simulation.EnsureSuccessStatusCode();

            using var simulated = JsonDocument.Parse(
                await simulation.Content.ReadAsStringAsync());

            var days = simulated.RootElement.GetProperty("days");

            Assert.Equal(21, days.GetArrayLength());

            Assert.Contains(
                days.EnumerateArray(),
                day => day.GetProperty("indicator")
                    .GetProperty("baselineReachablePairs")
                    .GetInt32() > 0);

            using var optimization = await client.PostAsJsonAsync(
                $"/api/scenarios/{scenarioId}/optimize",
                new
                {
                    profileIds,
                    originNodeIds = originIds,
                    timeLimitSeconds = 10,
                    analysisMode = "Verified"
                });

            optimization.EnsureSuccessStatusCode();

            using var optimized = JsonDocument.Parse(
                await optimization.Content.ReadAsStringAsync());

            var result = optimized.RootElement;

            Assert.True(
                result.GetProperty("isFeasible").GetBoolean());

            var originalCost = result
                .GetProperty("originalMetrics")
                .GetProperty("weightedCost")
                .GetInt64();

            var optimizedCost = result
                .GetProperty("optimizedMetrics")
                .GetProperty("weightedCost")
                .GetInt64();

            Assert.True(optimizedCost <= originalCost);

            Assert.Equal(
                2,
                result.GetProperty("interventions")
                    .GetArrayLength());

            foreach (var work in result
                .GetProperty("interventions")
                .EnumerateArray())
            {
                Assert.Equal(
                    2,
                    work.GetProperty("durationDays").GetInt32());
            }
        }
        finally
        {
            await factory.DeleteDatabaseAsync();
        }
    }

    private static async Task<JsonDocument> GetJson(
        HttpClient client,
        string path)
    {
        using var response = await client.GetAsync(path);

        response.EnsureSuccessStatusCode();

        return JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());
    }
}

