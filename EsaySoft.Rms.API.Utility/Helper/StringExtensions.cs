using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Utilities.Helper
{
    public static class StringExtensions
    {
        /// Removes all whitespace characters from the input string.
        public static string RemoveAllWhitespace(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;
            return new string(input.Where(c => !char.IsWhiteSpace(c)).ToArray());
        }

        public static bool IsValidFormatString(string format, int expectedPlaceholders)
        {
            try
            {
                // Create dummy arguments to test the format string
                object[] dummyArgs = new object[expectedPlaceholders];
                for (int i = 0; i < expectedPlaceholders; i++)
                {
                    dummyArgs[i] = $"arg{i}";
                }

                string result = string.Format(format, dummyArgs);
                return true; // Format is valid
            }
            catch (FormatException)
            {
                return false; // Format string is invalid
            }
        }
    }
}
