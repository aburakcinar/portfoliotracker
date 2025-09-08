using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PortfolioTracker.Imports.Currency.Services;
using System.ComponentModel.DataAnnotations;

namespace PortfolioTracker.Imports.Currency.Configuration
{
    /// <summary>
    /// Extension methods for service collection to register configuration and services
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds InfluxDB configuration and services to the service collection
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddInfluxDb(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Register and validate InfluxDB settings
            services.AddOptions<InfluxDbSettings>()
                .Bind(configuration.GetSection(InfluxDbSettings.SectionName))
                //.ValidateDataAnnotations()
                .Validate(settings =>
                {
                    // Custom validation logic
                    if (string.IsNullOrEmpty(settings.Url))
                        throw new ValidationException("InfluxDB URL is required. Set it in configuration or environment variables.");
                        
                    if (string.IsNullOrEmpty(settings.Token))
                        throw new ValidationException("InfluxDB Token is required. For development, set it using 'dotnet user-secrets set \"InfluxDB:Token\" \"your-token\"'. For production, use environment variable 'INFLUXDB__TOKEN'.");
                        
                    return true;
                }, "InfluxDB settings validation failed.")
                .ValidateOnStart();
            
            // Register InfluxDB service
            services.AddScoped<IInfluxDbService, InfluxDbService>();
            
            return services;
        }
    }
}
