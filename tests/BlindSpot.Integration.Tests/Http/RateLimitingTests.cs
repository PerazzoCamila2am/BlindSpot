using System.Net;
using Xunit;

namespace BlindSpot.Integration.Tests.Http;

public sealed class RateLimitingTests
{
    [Fact]
    public async Task ExcessiveRequestsAreRejected()
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();

        int rejected = 0;

        for (int index = 0; index < 125; index++)
        {
            using var response = await client.GetAsync(
                "/nonexistent-endpoint");

            if (response.StatusCode ==
                HttpStatusCode.TooManyRequests)
            {
                rejected++;
            }
        }

        Assert.True(
            rejected > 0,
            "Expected HTTP 429 after exceeding the limit.");
    }
}
