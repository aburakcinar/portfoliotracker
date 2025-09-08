using InfluxDB.Client;
using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Writes;
using PortfolioTracker.Imports.Currency.WebApi.Models;

namespace PortfolioTracker.Imports.Currency.WebApi.Services;

public interface IInfluxDbService : IDisposable
{
    /// <summary>
    /// Writes a single currency exchange rate to InfluxDB.
    /// </summary>
    /// <param name="rate">Currency exchange rate to write</param>
    /// <returns>True if write succeeded; otherwise false.</returns>
    Task<bool> WriteAsync(CurrencyExchangeRate rate);
}