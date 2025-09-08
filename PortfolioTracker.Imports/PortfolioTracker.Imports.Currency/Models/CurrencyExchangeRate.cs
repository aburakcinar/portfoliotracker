using System;

namespace PortfolioTracker.Imports.Currency.Models
{
    /// <summary>
    /// Represents a currency exchange rate at a specific point in time
    /// </summary>
    public class CurrencyExchangeRate
    {
        /// <summary>
        /// The base currency (usually EUR for ECB data)
        /// </summary>
        public string BaseCurrency { get; set; } = "EUR";
        
        /// <summary>
        /// The target currency code
        /// </summary>
        public string CurrencyCode { get; set; } = string.Empty;
        
        /// <summary>
        /// The exchange rate value
        /// </summary>
        public decimal Rate { get; set; }
        
        /// <summary>
        /// The date when this rate was published
        /// </summary>
        public DateTime Date { get; set; }
    }
}
