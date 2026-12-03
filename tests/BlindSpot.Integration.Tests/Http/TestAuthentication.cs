using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;

namespace BlindSpot.Integration.Tests.Http;

internal static class TestAuthentication
{
    private static readonly string SigningKey =
        Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

    private const string Password =
        "BlindSpot-Testing-Only!2027";

    public static void Configure(IWebHostBuilder builder)
    {
        builder.UseSetting("Jwt:SigningKey", SigningKey);
        builder.UseSetting("Jwt:Issuer", "BlindSpot.Tests");
        builder.UseSetting("Jwt:Audience", "BlindSpot.Tests.Client");
        builder.UseSetting("Jwt:ExpirationMinutes", "60");

        var users = new[]
        {
            ("test-admin", "Administrator"),
            ("test-planner", "Planner"),
            ("test-viewer", "Viewer")
        };

        var hasher = new PasswordHasher<string>();

        for (int index = 0; index < users.Length; index++)
        {
            var username = users[index].Item1;
            var role = users[index].Item2;

            var prefix = $"Authentication:Users:{index}";

            builder.UseSetting(
                $"{prefix}:Username", username);

            builder.UseSetting(
                $"{prefix}:Role", role);

            builder.UseSetting(
                $"{prefix}:PasswordHash",
                hasher.HashPassword(username, Password));
        }
    }

    public static async Task AuthenticateAsync(
        HttpClient client,
        string username = "test-planner")
    {
        using var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                username,
                password = Password
            });

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var token = document.RootElement
            .GetProperty("accessToken")
            .GetString();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", token);
    }
}
