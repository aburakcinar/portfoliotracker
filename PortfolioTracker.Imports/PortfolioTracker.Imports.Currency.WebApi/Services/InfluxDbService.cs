using InfluxDB.Client;
using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Writes;
using Microsoft.Extensions.Options;
using PortfolioTracker.Imports.Currency.WebApi.Configuration;
using PortfolioTracker.Imports.Currency.WebApi.Models;

namespace PortfolioTracker.Imports.Currency.WebApi.Services;

public class InfluxDbService : IInfluxDbService
{
    private readonly InfluxDBClient _client;
    private readonly string _bucket;
    private readonly string _org;

    public InfluxDbService(IOptions<InfluxDbSettings> settings)
    {
        var influxSettings = settings.Value;
        
        var options = new InfluxDBClientOptions(influxSettings.Url)
        {
            Token = influxSettings.Token
        };

        _client = new InfluxDBClient(options);
        _bucket = influxSettings.Bucket;
        _org = influxSettings.Org;
    }

    public async Task<bool> WriteAsync(CurrencyExchangeRate rate)
    {
        var writeApi = _client.GetWriteApiAsync();
        try
        {
            var point = PointData
                .Measurement("exchange_rate")
                .Tag("base_currency", rate.BaseCurrency)
                .Tag("currency", rate.CurrencyCode)
                .Field("rate", rate.Rate)
                .Timestamp(rate.Date.ToUniversalTime(), WritePrecision.S);

            await writeApi.WritePointAsync(point, _bucket, _org);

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
        _client?.Dispose();
    }
}
