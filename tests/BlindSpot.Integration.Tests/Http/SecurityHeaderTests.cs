using Xunit;

namespace BlindSpot.Integration.Tests.Http;

public sealed class SecurityHeaderTests
{
    [Theory]
    [InlineData("X-Content-Type-Options", "nosniff")]
    [InlineData("X-Frame-Options", "DENY")]
    [InlineData("Referrer-Policy", "strict-origin-when-cross-origin")]
    public async Task ResponsesContainSecurityHeaders(
        string header,
        string expectedValue)
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            "/nonexistent-endpoint");

        Assert.True(response.Headers.TryGetValues(
            header,
            out var values));

        Assert.Contains(expectedValue, values!);
    }
}
