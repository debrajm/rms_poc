using System.Collections.Concurrent;
using System.Globalization;

namespace EsaySoft.Rms.API.Utilities.Helper
{
    public static class CurrencyCultureHelper
    {
        // Cache lookups to avoid re-scanning cultures on every call
        private static readonly ConcurrentDictionary<string, CultureInfo> _currencyCultureCache = new();

        public static CultureInfo GetCultureForCurrency(string currencyCode)
        {
            if (string.IsNullOrEmpty(currencyCode))
                return CultureInfo.InvariantCulture;

            return _currencyCultureCache.GetOrAdd(currencyCode, code =>
            {
                foreach (var culture in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
                {
                    try
                    {
                        var region = new RegionInfo(culture.Name);

                        if (region.ISOCurrencySymbol.Equals(code, StringComparison.OrdinalIgnoreCase))
                        {
                            return culture;
                        }
                    }
                    catch (ArgumentException)
                    {
                        // Ignore invalid cultures
                    }
                }

                return CultureInfo.InvariantCulture;
            });
        }
    }
}
