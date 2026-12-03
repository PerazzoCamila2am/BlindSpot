using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Xunit;

namespace BlindSpot.Integration.Tests.Http;

public sealed class AuthenticationTests
{
    [Fact]
    public async Task AnonymousUserCannotAccessProtectedEndpoint()
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();

        using var response = await client.GetAsync(
            "/api/zones");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task InvalidCredentialsAreRejected()
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                username = "test-planner",
                password = "incorrect-password"
            });

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Theory]
    [InlineData("test-admin")]
    [InlineData("test-planner")]
    [InlineData("test-viewer")]
    public async Task ConfiguredUsersCanAuthenticate(
        string username)
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();

        await TestAuthentication.AuthenticateAsync(
            client, username);

        Assert.NotNull(
            client.DefaultRequestHeaders.Authorization);

        using var response = await client.GetAsync(
            "/api/zones/not-a-guid/network");

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task InvalidTokenIsRejected()
    {
        using var factory = new BlindSpotApiFactory();

        using var client = factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", "invalid-token");

        using var response = await client.GetAsync(
            "/api/zones");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }
}
