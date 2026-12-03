using Microsoft.AspNetCore.Identity;

namespace BlindSpot.Presentation.Security;

public sealed class ConfiguredUserService(
    IConfiguration configuration)
{
    public string? ValidateCredentials(
        string username,
        string password)
    {
        var users = configuration
            .GetSection("Authentication:Users")
            .GetChildren();

        foreach (var user in users)
        {
            if (!string.Equals(
                user["Username"],
                username,
                StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var hash = user["PasswordHash"];

            var role = user["Role"];

            if (string.IsNullOrWhiteSpace(hash) ||
                role is not (
                    BlindSpotRoles.Administrator or
                    BlindSpotRoles.Planner or
                    BlindSpotRoles.Viewer))
            {
                return null;
            }

            var hasher = new PasswordHasher<string>();

            PasswordVerificationResult verification;

            try
            {
                verification = hasher.VerifyHashedPassword(
                    username,
                    hash,
                    password);
            }
            catch (FormatException)
            {
                return null;
            }

            return verification ==
                PasswordVerificationResult.Failed
                    ? null
                    : role;
        }

        return null;
    }
}

