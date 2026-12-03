using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MenuQr.Api.Application.Helpers;

public static partial class SlugHelper
{
    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumericRegex();

    public static string Slugify(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var normalized = input.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(c);
            }
        }

        var lower = sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant().Trim();
        return NonAlphanumericRegex().Replace(lower, "-").Trim('-');
    }
}
