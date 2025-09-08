using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PortfolioTracker.Imports.Currency.Configuration;
using PortfolioTracker.Imports.Currency.Models;
using PortfolioTracker.Imports.Currency.Services;

class Program
{
    static async Task Main(string[] args)
    {
        // Build host with configuration and DI
        var builder = Host.CreateApplicationBuilder(args);

        // Augment configuration per Windsurf rules: appsettings + user secrets + env vars
        builder.Configuration
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
            .AddUserSecrets<Program>(optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();

        // Register services
        builder.Services.AddInfluxDb(builder.Configuration);

        using var host = builder.Build();
        using var scope = host.Services.CreateScope();
        var services = scope.ServiceProvider;

        Console.WriteLine($"Starting ECB currency data import...");

        // Resolve services from DI
        var influxDbService = services.GetRequiredService<IInfluxDbService>();

        // Resolve configuration values
        var configuration = services.GetRequiredService<IConfiguration>();
        var dataFolder = configuration["DataFolder"] ?? "Data";
        var currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        var filePath = Path.Combine(currentDirectory, dataFolder, "eurofxref-sdmx.xml");

        // Check if file exists
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Error: File not found at {filePath}");
            return;
        }

        Console.WriteLine($"Found ECB XML file at {filePath}");

        var parser = new EcbXmlParser(influxDbService);

        await parser.ParseXml(filePath);

        Console.WriteLine("Currency data import completed successfully");
    }
}
