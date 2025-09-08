using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace PortfolioTracker.Imports.Currency.WebApi.Requests;

public static class HealthCheckEndpointExtension
{
    public static void MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", HealthAsync)
            .WithName("Health")
            .WithOpenApi();
    }

    private static IResult HealthAsync()
    {
        // Simple OK to indicate the app is up
        return Results.Ok(new
        {
            status = "OK",
            timestamp = DateTime.UtcNow,
            service = "PortfolioTracker.Imports.Currency.WebApi"
        });
    }
}
