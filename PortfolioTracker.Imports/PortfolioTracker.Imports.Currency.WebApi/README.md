# PortfolioTracker.Imports.Currency.WebApi

## Configuration Setup

This application uses the .NET Options pattern for configuration, following the Windsurf configuration rules.

### Setting Up User Secrets

For development, sensitive data like API tokens should be stored in user secrets, not in appsettings.json files.

To set up user secrets for this application:

1. Initialize user secrets for the project (if not already done):
   ```
   dotnet user-secrets init --project PortfolioTracker.Imports.Currency.WebApi.csproj
   ```

2. Add the InfluxDB token to user secrets:
   ```
   dotnet user-secrets set "InfluxDB:Token" "your-influxdb-token" --project PortfolioTracker.Imports.Currency.WebApi.csproj
   ```

3. List all secrets to verify:
   ```
   dotnet user-secrets list --project PortfolioTracker.Imports.Currency.WebApi.csproj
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


### Docker

To build the Docker image:

docker build -f PortfolioTracker.Imports.Currency.WebApi/Dockerfile -t portfoliotracker.imports.currency.webapi:latest --build-arg BUILD_CONFIGURATION=Release .
