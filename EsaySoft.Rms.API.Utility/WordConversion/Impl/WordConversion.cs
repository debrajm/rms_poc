using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.Utilities.WordConversion.Impl
{
    public class WordConversion : IWordConversion
    {
        public string ConvertAmountToWords(decimal amount, string currencyCode, string majorUnit, string minorUnit)
        {
            if (currencyCode == null) currencyCode = "UNKNOWN";
            var absAmount = Math.Abs(amount);
            long integerPart = (long)Math.Floor(absAmount);
            int fractionalPart = (int)Math.Round((absAmount - integerPart) * 100);

            bool useIndianNumbering = false;
            if (!string.IsNullOrEmpty(currencyCode))
            {
                if (currencyCode.Equals("INR", StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrWhiteSpace(majorUnit) && majorUnit.ToLower().Contains("rupee")))
                {
                    useIndianNumbering = true;
                }
            }

            string integerWords = useIndianNumbering ? NumberToWordsIndian(integerPart) : NumberToWordsInternational(integerPart);
            if (string.IsNullOrWhiteSpace(integerWords))
                integerWords = "Zero";

            string result;
            if (fractionalPart > 0)
            {
                string fractionalWords = NumberToWordsInternational(fractionalPart); // fractional part always <100 so international works fine
                result = $"{integerWords} {majorUnit} and {fractionalWords} {minorUnit} Only";
            }
            else
            {
                result = $"{integerWords} {majorUnit} Only";
            }

            if (amount < 0)
                result = "Minus " + result;

            return result;
        }

        private static readonly string[] UnitsMap = { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
    "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };

        private static readonly string[] TensMap = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

        private string NumberToWordsInternational(long number)
        {
            if (number == 0)
                return "Zero";

            if (number < 0)
                return "Minus " + NumberToWordsInternational(Math.Abs(number));

            var parts = new List<string>();

            if ((number / 1_000_000_000) > 0)
            {
                parts.Add(NumberToWordsInternational(number / 1_000_000_000) + " Billion");
                number %= 1_000_000_000;
            }
            if ((number / 1_000_000) > 0)
            {
                parts.Add(NumberToWordsInternational(number / 1_000_000) + " Million");
                number %= 1_000_000;
            }
            if ((number / 1_000) > 0)
            {
                parts.Add(NumberToWordsInternational(number / 1_000) + " Thousand");
                number %= 1_000;
            }
            if ((number / 100) > 0)
            {
                parts.Add(NumberToWordsInternational(number / 100) + " Hundred");
                number %= 100;
            }
            if (number > 0)
            {
                if (parts.Count != 0)
                    parts.Add("and");

                if (number < 20)
                    parts.Add(UnitsMap[number]);
                else
                {
                    var tens = TensMap[number / 10];
                    var units = number % 10;
                    parts.Add(units == 0 ? tens : $"{tens} {UnitsMap[units]}");
                }
            }

            return string.Join(" ", parts).Trim();
        }

        private string NumberToWordsIndian(long number)
        {
            if (number == 0)
                return "Zero";

            if (number < 0)
                return "Minus " + NumberToWordsIndian(Math.Abs(number));

            // Indian system groups: ones, tens, hundreds, thousands (2 digits), lakhs (2 digits), crores (2 digits), etc.
            var parts = new List<string>();

            long crore = number / 10000000;
            if (crore > 0)
            {
                parts.Add(NumberToWordsInternational(crore) + " Crore");
                number %= 10000000;
            }

            long lakh = number / 100000;
            if (lakh > 0)
            {
                parts.Add(NumberToWordsInternational(lakh) + " Lakh");
                number %= 100000;
            }

            long thousand = number / 1000;
            if (thousand > 0)
            {
                parts.Add(NumberToWordsInternational(thousand) + " Thousand");
                number %= 1000;
            }

            if ((number / 100) > 0)
            {
                parts.Add(NumberToWordsInternational(number / 100) + " Hundred");
                number %= 100;
            }

            if (number > 0)
            {
                if (parts.Count != 0)
                    parts.Add("and");

                if (number < 20)
                    parts.Add(UnitsMap[number]);
                else
                {
                    var tens = TensMap[number / 10];
                    var units = number % 10;
                    parts.Add(units == 0 ? tens : $"{tens} {UnitsMap[units]}");
                }
            }

            return string.Join(" ", parts).Trim();
        }
    }
}
