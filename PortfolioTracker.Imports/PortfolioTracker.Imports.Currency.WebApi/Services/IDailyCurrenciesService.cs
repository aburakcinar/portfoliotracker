using PortfolioTracker.Imports.Currency.WebApi.Models;

namespace PortfolioTracker.Imports.Currency.WebApi.Services;

public interface IDailyCurrenciesService
{
    IEnumerable<CurrencyExchangeRate> GetDailyCurrencies();
}
