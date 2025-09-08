using System.Net.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PortfolioTracker.Imports.Currency.WebApi.Services;

namespace PortfolioTracker.Imports.Currency.WebApi.Requests;

public static class ImportDailyCurrencyRatesEndpointExtension
{
    public static void MapImportDailyCurrencyRates(this IEndpointRouteBuilder app)
    {
        app.MapPost(@"/daily", ImportDailyCurrenciesAsync)
            .WithName(nameof(ImportDailyCurrenciesAsync))
            .WithOpenApi();
    }

    private static async Task<IResult> ImportDailyCurrenciesAsync(HttpContext httpContext)
    {
        var dailyCurrenciesService = httpContext.RequestServices.GetRequiredService<IDailyCurrenciesService>();
        var influxDbService = httpContext.RequestServices.GetRequiredService<IInfluxDbService>();
        
        try
        {
            // Get currency rates from the service
            var currencyRates = dailyCurrenciesService.GetDailyCurrencies().ToList();
            
            if (!currencyRates.Any())
            {
                return Results.BadRequest("Failed to retrieve currency rates");
            }
            
            // Write rates to InfluxDB
            int successCount = 0;
            foreach (var rate in currencyRates)
            {
                var success = await influxDbService.WriteAsync(rate);
                if (success)
                {
                    successCount++;
                }
            }
            
            return Results.Ok(new { 
                ImportedCount = successCount,
                TotalCount = currencyRates.Count,
                Date = currencyRates.FirstOrDefault()?.Date.ToString("yyyy-MM-dd") ?? DateTime.Today.ToString("yyyy-MM-dd")
            });
        }
        catch (Exception ex)
        {
            return Results.Problem("Failed to import currency rates: " + ex.Message);
        }
    }
}