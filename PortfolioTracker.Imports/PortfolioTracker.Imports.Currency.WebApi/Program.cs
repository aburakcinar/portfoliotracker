using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PortfolioTracker.Imports.Currency.WebApi.Configuration;
using PortfolioTracker.Imports.Currency.WebApi.Requests;
using PortfolioTracker.Imports.Currency.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IDailyCurrenciesService, DailyCurrenciesService>();
// Register InfluxDB configuration and services
builder.Services.AddInfluxDb(builder.Configuration);

// Add user secrets in development environment
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

var app = builder.Build();

// Validate configuration at startup
ValidateConfiguration(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var mapGroup = app.MapGroup(@"/api/import");

mapGroup.MapImportDailyCurrencyRates();

// Health endpoint (outside of /api/import group)
mapGroup.MapHealthEndpoints();

app.Run();

// Helper method to validate configuration
void ValidateConfiguration(IServiceProvider services)
{
    // Force validation by resolving all IOptions<T> that have validation
    using var scope = services.CreateScope();
    var influxSettings = scope.ServiceProvider.GetRequiredService<IOptions<InfluxDbSettings>>().Value;
    
    // Log validation success
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Configuration validated successfully");
}