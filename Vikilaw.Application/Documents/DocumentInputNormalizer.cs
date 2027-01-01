using System.Globalization;
using Vikilaw.Application.Clients;

namespace Vikilaw.Application.Documents;

public static class DocumentInputNormalizer
{
    /// <summary>
    /// Strips any path, control and bidirectional-override characters, and normalizes Persian letters
    /// and digits the same way search text is normalized, so that search by name matches.
    /// </summary>
    public static string NormalizeFileName(string? value)
    {
        var name = value ?? string.Empty;
        name = name[(name.LastIndexOfAny(['/', '\\']) + 1)..];

        var characters = name
            .Where(c => !char.IsControl(c) && !IsBidiControl(c))
            .ToArray();

        return ClientInputNormalizer
            .NormalizePersianLetters(ClientInputNormalizer.NormalizeDigits(new string(characters)))
            .Trim();
    }

    public static string? NormalizeDescription(string? value) => ClientInputNormalizer.NormalizeOptionalText(value);

    private static bool IsBidiControl(char c) =>
        CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.Format
        && c is >= '\u202A' and <= '\u202E' or >= '\u2066' and <= '\u2069';
}
