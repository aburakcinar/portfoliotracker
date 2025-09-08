using System.Xml;
using PortfolioTracker.Imports.Currency.Models;

namespace PortfolioTracker.Imports.Currency.Services;

public class EcbXmlParser
{
    private readonly IInfluxDbService m_influxDbService;

    public EcbXmlParser(IInfluxDbService influxDbService)
    {
        m_influxDbService = influxDbService;
    }
    
    /// <summary>
    /// Parses an ECB XML file and returns a collection of currency exchange rates
    /// </summary>
    /// <param name="filePath">Path to the ECB XML file</param>
    /// <returns>Collection of currency exchange rates</returns>
    public async Task ParseXml(string filePath)
    {
        using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        using var reader = XmlReader.Create(fileStream);
        
        string? sourceCurrency = null;
        string? baseCurrency = null;
        
        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.Name == "Series")
            {
                // Get the currency codes from Series element attributes
                sourceCurrency = reader.GetAttribute("CURRENCY");
                baseCurrency = reader.GetAttribute("CURRENCY_DENOM");
                
                // Process all Obs elements within this Series
                while (reader.Read())
                {
                    if (reader is { NodeType: XmlNodeType.EndElement, Name: "Series" })
                    {
                        // End of this Series element
                        break;
                    }
                    
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == "Obs")
                    {
                        // Get the date and rate from Obs element attributes
                        string? dateStr = reader.GetAttribute("TIME_PERIOD");
                        string? rateStr = reader.GetAttribute("OBS_VALUE");
                        
                        if (!string.IsNullOrEmpty(dateStr) && !string.IsNullOrEmpty(rateStr) && 
                            !string.IsNullOrEmpty(sourceCurrency) && !string.IsNullOrEmpty(baseCurrency) &&
                            DateTime.TryParse(dateStr, out DateTime date) && 
                            decimal.TryParse(rateStr, out decimal rate))
                        {
                            // results.Add(new CurrencyExchangeRate
                            // {
                            //     BaseCurrency = baseCurrency,
                            //     CurrencyCode = sourceCurrency,
                            //     Rate = rate,
                            //     Date = date
                            // });
                            
                            var item = new CurrencyExchangeRate
                            {
                                BaseCurrency = baseCurrency,
                                CurrencyCode = sourceCurrency,
                                Rate = rate,
                                Date = date
                            };

                            await m_influxDbService.WriteAsync(item);
                        }
                    }
                }
            }
        }
    }
}
