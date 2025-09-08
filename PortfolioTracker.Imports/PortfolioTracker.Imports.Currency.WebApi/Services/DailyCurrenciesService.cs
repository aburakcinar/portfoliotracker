using System.Xml.Linq;
using PortfolioTracker.Imports.Currency.WebApi.Models;

namespace PortfolioTracker.Imports.Currency.WebApi.Services;

public class DailyCurrenciesService : IDailyCurrenciesService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<DailyCurrenciesService> _logger;
    private const string EcbDailyRatesUrl = "https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml";

    public DailyCurrenciesService(IHttpClientFactory httpClientFactory, ILogger<DailyCurrenciesService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public IEnumerable<CurrencyExchangeRate> GetDailyCurrencies()
    {
        try
        {
            var xmlContent = FetchXmlContentAsync().GetAwaiter().GetResult();
            return ParseCurrencyRates(xmlContent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get daily currency rates");
            return Enumerable.Empty<CurrencyExchangeRate>();
        }
    }

    private async Task<string> FetchXmlContentAsync()
    {
        using var httpClient = _httpClientFactory.CreateClient();
        var response = await httpClient.GetAsync(EcbDailyRatesUrl);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    private IEnumerable<CurrencyExchangeRate> ParseCurrencyRates(string xmlContent)
    {
        var result = new List<CurrencyExchangeRate>();
        
        try
        {
            // Parse XML document
            var xDocument = XDocument.Parse(xmlContent);
            
            // Define namespaces used in the XML
            XNamespace gesmes = "http://www.gesmes.org/xml/2002-08-01";
            XNamespace ecb = "http://www.ecb.int/vocabulary/2002-08-01/eurofxref";
            
            // Get the date from the Cube element with time attribute
            var cubeWithTime = xDocument.Descendants(ecb + "Cube")
                .FirstOrDefault(x => x.Attribute("time") != null);
                
            if (cubeWithTime == null)
            {
                _logger.LogWarning("Could not find date information in the ECB XML data");
                return result;
            }
            
            var dateString = cubeWithTime.Attribute("time")?.Value;
            if (!DateTime.TryParse(dateString, out var rateDate))
            {
                _logger.LogWarning("Could not parse date from ECB XML: {DateString}", dateString);
                rateDate = DateTime.Today;
            }
            
            // Extract all currency rates
            var currencyCubes = cubeWithTime.Elements(ecb + "Cube");
            foreach (var cube in currencyCubes)
            {
                var currencyCode = cube.Attribute("currency")?.Value;
                var rateString = cube.Attribute("rate")?.Value;
                
                if (string.IsNullOrEmpty(currencyCode) || string.IsNullOrEmpty(rateString))
                {
                    continue;
                }
                
                if (decimal.TryParse(rateString, System.Globalization.NumberStyles.Any, 
                    System.Globalization.CultureInfo.InvariantCulture, out var rate))
                {
                    result.Add(new CurrencyExchangeRate
                    {
                        BaseCurrency = "EUR",
                        CurrencyCode = currencyCode,
                        Rate = rate,
                        Date = rateDate
                    });
                }
                else
                {
                    _logger.LogWarning("Could not parse rate for currency {CurrencyCode}: {RateString}", 
                        currencyCode, rateString);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing ECB XML data");
        }
        
        return result;
    }
}
