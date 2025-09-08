using Microsoft.Extensions.Configuration;

namespace PortfolioTracker.Imports.Currency.Services
{
    public class ConfigurationService
    {
        private readonly IConfiguration _configuration;
        
        public ConfigurationService()
        {
            _configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddUserSecrets<ConfigurationService>()
                .AddEnvironmentVariables()
                .Build();
        }
        
        public string GetInfluxDbUrl() => _configuration["InfluxDB:Url"] ?? "http://database.narayan.home:8086";
        
        public string GetInfluxDbToken() => _configuration["InfluxDB:Token"] ?? 
            throw new InvalidOperationException("InfluxDB token not found in configuration. " +
                                              "Please set it using 'dotnet user-secrets set \"InfluxDB:Token\" \"your-token\"'");
        
        public string GetInfluxDbBucket() => _configuration["InfluxDB:Bucket"] ?? "narayan-bucket";
        
        public string GetInfluxDbOrg() => _configuration["InfluxDB:Org"] ?? "narayan";
        
        public string GetDataFolderPath() => _configuration["DataFolder"] ?? "Data";
    }
}
