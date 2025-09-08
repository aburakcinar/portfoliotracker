# PortfolioTracker.Imports.Currency

## Configuration Setup

This library uses the .NET Options pattern for configuration, following the Windsurf configuration rules.

### Setting Up User Secrets

For development, sensitive data like API tokens should be stored in user secrets, not in appsettings.json files.

To set up user secrets for this library when used in a console application:

1. Initialize user secrets for the project:
   ```
   dotnet user-secrets init --project PortfolioTracker.Imports.Currency.csproj
   ```

2. Add the InfluxDB token to user secrets:
   ```
   dotnet user-secrets set "InfluxDB:Token" "your-influxdb-token" --project PortfolioTracker.Imports.Currency.csproj
   ```

3. List all secrets to verify:
   ```
   dotnet user-secrets list --project PortfolioTracker.Imports.Currency.csproj
   ```

### Configuration Hierarchy

The application loads configuration in the following order (later sources override earlier ones):

1. Default values (in code)
2. appsettings.json
3. appsettings.{Environment}.json
4. User secrets (Development only)
5. Environment variables

### Environment Variables

For production environments, use environment variables instead of user secrets:

- `INFLUXDB__URL` - InfluxDB server URL
- `INFLUXDB__TOKEN` - InfluxDB authentication token
- `INFLUXDB__BUCKET` - InfluxDB bucket name
- `INFLUXDB__ORG` - InfluxDB organization name

Note: Double underscores (`__`) in environment variable names represent the colon (`:`) separator in configuration keys.

### Using the Configuration in Your Application

To use this configuration in your application:

```csharp
// In Program.cs or Startup.cs
using PortfolioTracker.Imports.Currency.Configuration;

// Add configuration and services
services.AddInfluxDb(configuration);

// Use the service via dependency injection
public class YourService
{
    private readonly IInfluxDbService _influxDbService;
    
    public YourService(IInfluxDbService influxDbService)
    {
        _influxDbService = influxDbService;
    }
    
    public async Task DoSomething()
    {
        // Use the service
        await _influxDbService.WriteAsync(yourData);
    }
}
```
