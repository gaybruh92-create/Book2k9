using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Bookstore2k9.Services;

/// <summary>
/// Chuẩn hóa chuỗi tiếng Việt không dấu để hỗ trợ tìm kiếm và phân tích từ khóa thông minh.
/// </summary>
public static partial class VietnameseTextHelper
{
    public static string RemoveDiacritics(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var formD = input.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(formD.Length);
        foreach (var ch in formD)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        var plain = sb.ToString()
            .Normalize(NormalizationForm.FormC)
            .Replace('đ', 'd')
            .Replace('Đ', 'D')
            .ToLowerInvariant();

        return MultiWhitespaceRegex().Replace(plain, " ").Trim();
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex MultiWhitespaceRegex();
}
