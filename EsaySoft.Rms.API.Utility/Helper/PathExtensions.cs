using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Utilities.Helper
{
    public static class PathExtensions
    {
        public static string SanitizePathSegment(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            var invalidChars = Path.GetInvalidFileNameChars();

            var sanitized = new string(
                value.Where(ch => !invalidChars.Contains(ch)).ToArray());

            return sanitized
                .Replace(" ", "")
                .Replace("--", "-")
                .Trim();
        }

        public static List<string> ToPathList(this string? outputPath)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
                return new List<string>();

            return outputPath
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .ToList();
        }
    }

}
