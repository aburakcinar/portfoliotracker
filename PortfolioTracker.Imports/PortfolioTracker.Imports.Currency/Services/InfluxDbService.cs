using InfluxDB.Client;
using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Core;
using InfluxDB.Client.Writes;
using Microsoft.Extensions.Options;
using PortfolioTracker.Imports.Currency.Configuration;
using PortfolioTracker.Imports.Currency.Models;

namespace PortfolioTracker.Imports.Currency.Services
{
    public class InfluxDbService : IInfluxDbService
    {
        private readonly InfluxDBClient m_client;
        private readonly string m_bucket;
        private readonly string m_org;
        private readonly InfluxDbSettings m_influxSettings;

        public InfluxDbService(IOptions<InfluxDbSettings> settings)
        {
            m_influxSettings = settings.Value;
            
            // Create InfluxDB client options
            var options = new InfluxDBClientOptions(m_influxSettings.Url)
            {
                Token = m_influxSettings.Token
            };
            
            m_client = new InfluxDBClient(options);
            m_bucket = m_influxSettings.Bucket;
            m_org = m_influxSettings.Org;
        }

        /// <summary>
        /// Writes currency exchange rates to InfluxDB
        /// </summary>
        /// <param name="rates">List of currency exchange rates to write</param>
        /// <returns>Number of rates written</returns>
        public async Task<bool> WriteAsync(CurrencyExchangeRate rate)
        {
            var writeApi = m_client.GetWriteApiAsync();
            try
            {
                var point = PointData
                    .Measurement("exchange_rate")
                    .Tag("base_currency", rate.BaseCurrency)
                    .Tag("currency", rate.CurrencyCode)
                    .Field("rate", rate.Rate)
                    .Timestamp(rate.Date.ToUniversalTime(), WritePrecision.S);

                await writeApi.WritePointAsync(point, m_bucket, m_org);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to InfluxDB: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            m_client?.Dispose();
        }
    }
}