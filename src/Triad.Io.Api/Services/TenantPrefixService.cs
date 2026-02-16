using System.Globalization;
using System.Text;

namespace Triad.Io.Api.Services;

public sealed class TenantPrefixService
{
    public string Create(string businessName)
    {
        var normalized = businessName.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();

        foreach (var ch in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(ch))
            {
                sb.Append(ch);
            }
        }

        var basePrefix = sb.Length > 0 ? sb.ToString() : "tenant";
        var suffix = Random.Shared.Next(1000, 9999);
        return $"{basePrefix}-{suffix}";
    }
}

