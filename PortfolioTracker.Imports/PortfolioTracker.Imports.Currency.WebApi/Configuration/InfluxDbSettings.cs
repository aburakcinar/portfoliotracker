using System.ComponentModel.DataAnnotations;

namespace PortfolioTracker.Imports.Currency.WebApi.Configuration
{
    public class InfluxDbSettings
    {
        public const string SectionName = "InfluxDB";
        
        [Required]
        public string Url { get; set; } = "http://database.narayan.home:8086";
        
        [Required]
        public string Token { get; set; } = string.Empty;
        
        public string Bucket { get; set; } = "narayan-bucket";
        
        public string Org { get; set; } = "narayan";
    }
}
