using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

var envPath = Path.GetFullPath(".env");

if (File.Exists(envPath))
{
    Console.WriteLine(
        "Existing .env preserved. No credentials were overwritten.");

    return;
}

static string GeneratePassword()
{
    return "Bs!" + Convert.ToHexString(
        RandomNumberGenerator.GetBytes(16));
}

var databasePassword = Convert.ToHexString(
    RandomNumberGenerator.GetBytes(24));

var signingKey = Convert.ToBase64String(
    RandomNumberGenerator.GetBytes(64));

var adminPassword = GeneratePassword();
var plannerPassword = GeneratePassword();
var viewerPassword = GeneratePassword();

var hasher = new PasswordHasher<string>();

var variables = new[]
{
    $"POSTGRES_PASSWORD={databasePassword}",

    $"JWT_SIGNING_KEY={signingKey}",

    $"ADMIN_PASSWORD_HASH={hasher.HashPassword("admin", adminPassword)}",

    $"PLANNER_PASSWORD_HASH={hasher.HashPassword("planner", plannerPassword)}",

    $"VIEWER_PASSWORD_HASH={hasher.HashPassword("viewer", viewerPassword)}"
};

File.WriteAllLines(
    envPath,
    variables,
    new UTF8Encoding(false));

Console.WriteLine();
Console.WriteLine("========================================");
Console.WriteLine("           BLINDSPOT SETUP");
Console.WriteLine("========================================");
Console.WriteLine();
Console.WriteLine($"Administrator: admin / {adminPassword}");
Console.WriteLine($"Planner: planner / {plannerPassword}");
Console.WriteLine($"Viewer: viewer / {viewerPassword}");
Console.WriteLine();
Console.WriteLine("Save these credentials securely.");
Console.WriteLine("Passwords will not be displayed again.");
Console.WriteLine();
Console.WriteLine("Environment configuration generated.");
