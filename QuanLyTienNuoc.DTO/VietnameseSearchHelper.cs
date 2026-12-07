using System.Globalization;
using System.Text;

namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Bộ chuẩn hóa và so khớp tìm kiếm thông minh Tiếng Việt:
/// - Tự động bỏ dấu Tiếng Việt (bao gồm đ/Đ -> d) và không phân biệt chữ hoa/thường
/// - Hỗ trợ tìm kiếm đa từ khóa rời nhau (Multi-Token) chéo trên nhiều trường thông tin của một bản ghi
/// </summary>
public static class VietnameseSearchHelper
{
    public static string Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        string decomposed = input.Trim().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (char ch in decomposed)
        {
            UnicodeCategory cat = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (cat != UnicodeCategory.NonSpacingMark)
            {
                char mapped = ch switch
                {
                    'đ' or 'Đ' => 'd',
                    _ => char.ToLowerInvariant(ch)
                };
                sb.Append(mapped);
            }
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    public static string[] SplitTokens(string? query)
    {
        string norm = Normalize(query);
        return string.IsNullOrEmpty(norm)
            ? Array.Empty<string>()
            : norm.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }

    /// <summary>
    /// Kiểm tra xem tất cả các từ khóa trong query (đã bỏ dấu) có xuất hiện trong tổ hợp các trường fields hay không.
    /// </summary>
    public static bool MatchesAllTokens(string[] normalizedTokens, params string?[] fields)
    {
        if (normalizedTokens == null || normalizedTokens.Length == 0)
            return true;

        var combined = new StringBuilder(128);
        foreach (string? field in fields)
        {
            if (!string.IsNullOrWhiteSpace(field))
            {
                if (combined.Length > 0)
                    combined.Append(' ');
                combined.Append(Normalize(field));
            }
        }

        string haystack = combined.ToString();
        if (haystack.Length == 0)
            return false;

        foreach (string token in normalizedTokens)
        {
            if (!haystack.Contains(token, StringComparison.Ordinal))
                return false;
        }
        return true;
    }

    public static bool Matches(string? query, params string?[] fields)
    {
        string[] tokens = SplitTokens(query);
        return MatchesAllTokens(tokens, fields);
    }
}
