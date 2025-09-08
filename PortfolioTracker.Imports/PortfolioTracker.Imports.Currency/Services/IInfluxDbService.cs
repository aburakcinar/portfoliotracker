using PortfolioTracker.Imports.Currency.Models;

namespace PortfolioTracker.Imports.Currency.Services
{
    public interface IInfluxDbService : IDisposable
    {
        /// <summary>
        /// Writes currency exchange rates to InfluxDB
        /// </summary>
        /// <param name="rate">Currency exchange rate to write</param>
        /// <returns>True if write succeeded; otherwise false.</returns>
        Task<bool> WriteAsync(CurrencyExchangeRate rate);
    }
}
