using Microsoft.AspNetCore.Authorization;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace BlindSpot.Presentation.Security;

public static class AuthenticationConfiguration
{
    public static IServiceCollection AddBlindSpotAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection("Jwt");

        var settings = section.Get<JwtSettings>()
            ?? new JwtSettings();

        if (Encoding.UTF8.GetByteCount(
            settings.SigningKey) < 32)
        {
            throw new InvalidOperationException(
                "JWT signing key must contain at least 32 bytes.");
        }

        services.Configure<JwtSettings>(section);

        services.AddScoped<JwtTokenService>();
        services.AddScoped<ConfiguredUserService>();

        services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,

                        ValidIssuer = settings.Issuer,

                        ValidateAudience = true,

                        ValidAudience = settings.Audience,

                        ValidateLifetime = true,

                        ValidateIssuerSigningKey = true,

                        RequireSignedTokens = true,

                        RequireExpirationTime = true,

                        ValidAlgorithms = new[]
                        {
                            SecurityAlgorithms.HmacSha256
                        },

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    settings.SigningKey)),

                        ClockSkew = TimeSpan.FromSeconds(30)
                    };
            });

        services.AddAuthorization(options =>
        {
            options.DefaultPolicy =
                new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .RequireRole(
                        BlindSpotRoles.Administrator,
                        BlindSpotRoles.Planner,
                        BlindSpotRoles.Viewer)
                    .Build();

            options.AddPolicy(
                BlindSpotRoles.PlanningPolicy,
                policy => policy.RequireRole(
                    BlindSpotRoles.Administrator,
                    BlindSpotRoles.Planner));
        });

        return services;
    }
}



