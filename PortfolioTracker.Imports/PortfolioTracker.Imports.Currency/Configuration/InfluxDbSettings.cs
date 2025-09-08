using System.ComponentModel.DataAnnotations;

namespace PortfolioTracker.Imports.Currency.Configuration
{
    /// <summary>
    /// Configuration settings for InfluxDB connection
    /// </summary>
    public class InfluxDbSettings
    {
        /// <summary>
        /// The section name in configuration files
        /// </summary>
        public const string SectionName = "InfluxDB";
        
        /// <summary>
        /// InfluxDB server URL
        /// </summary>
        [Required(ErrorMessage = "InfluxDB URL is required")]
        [Url(ErrorMessage = "InfluxDB URL must be a valid URL")]
        public string Url { get; set; } = "http://database.narayan.home:8086";
        
        /// <summary>
        /// InfluxDB authentication token
        /// </summary>
        [Required(ErrorMessage = "InfluxDB Token is required")]
        public string Token { get; set; } = string.Empty;
        
        /// <summary>
        /// InfluxDB bucket name
        /// </summary>
        [Required(ErrorMessage = "InfluxDB Bucket is required")]
        public string Bucket { get; set; } = "narayan-bucket";
        
        /// <summary>
        /// InfluxDB organization name
        /// </summary>
        [Required(ErrorMessage = "InfluxDB Organization is required")]
        public string Org { get; set; } = "narayan";
    }
}
