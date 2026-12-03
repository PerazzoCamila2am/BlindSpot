using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace BlindSpot.Presentation.Security;

public static class SecurityConfiguration
{
    public static IServiceCollection AddBlindSpotSecurity(
        this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode =
                StatusCodes.Status429TooManyRequests;

            options.GlobalLimiter =
                PartitionedRateLimiter.Create<HttpContext, string>(
                    context =>
                    {
                        var client =
                            context.Connection.RemoteIpAddress?.ToString()
                            ?? "unknown";

                        return RateLimitPartition.GetFixedWindowLimiter(
                            client,
                            _ => new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = 120,
                                Window = TimeSpan.FromMinutes(1),
                                QueueLimit = 0,
                                AutoReplenishment = true
                            });
                    });

            options.AddPolicy("computational", context =>
            {
                var client =
                    context.Connection.RemoteIpAddress?.ToString()
                    ?? "unknown";

                return RateLimitPartition.GetConcurrencyLimiter(
                    client,
                    _ => new ConcurrencyLimiterOptions
                    {
                        PermitLimit = 2,
                        QueueLimit = 0
                    });
            });

            options.OnRejected = async (context, cancellationToken) =>
            {
                await Results.Problem(
                    statusCode: StatusCodes.Status429TooManyRequests,
                    title: "Request limit exceeded",
                    detail: "Too many requests. Try again later."
                ).ExecuteAsync(context.HttpContext);
            };
        });

        return services;
    }
}
