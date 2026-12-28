using Vikilaw.Application.Clients.DTOs;

namespace Vikilaw.Application.Clients;

public static class ClientInputNormalizer
{
    public static string NormalizeDigits(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var characters = value.ToCharArray();

        for (var i = 0; i < characters.Length; i++)
        {
            var c = characters[i];

            if (c is >= '\u06F0' and <= '\u06F9')
            {
                characters[i] = (char)('0' + (c - '\u06F0'));
            }
            else if (c is >= '\u0660' and <= '\u0669')
            {
                characters[i] = (char)('0' + (c - '\u0660'));
            }
        }

        return new string(characters);
    }

    public static string NormalizePersianLetters(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return value
            .Replace('\u064A', '\u06CC')
            .Replace('\u0649', '\u06CC')
            .Replace('\u0643', '\u06A9');
    }

    public static string CollapseSpaces(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return string.Join(' ', value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }

    public static string NormalizeName(string? value) =>
        CollapseSpaces(NormalizePersianLetters(value ?? string.Empty));

    public static string NormalizeNationalId(string? value) =>
        NormalizeDigits((value ?? string.Empty).Trim());

    public static bool IsValidNationalId(string? value)
    {
        var normalized = NormalizeNationalId(value);

        return normalized.Length == ClientRules.NationalIdLength
               && normalized.All(c => c is >= '0' and <= '9');
    }

    public static string? NormalizePhone(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var normalized = NormalizeDigits(value.Trim());

        return new string(normalized.Where(c => c is not (' ' or '-' or '(' or ')')).ToArray());
    }

    public static bool IsValidPhone(string? value)
    {
        var normalized = NormalizePhone(value);

        if (normalized is null)
        {
            return true;
        }

        var digits = normalized.StartsWith('+') ? normalized[1..] : normalized;

        return digits.Length is >= ClientRules.PhoneMinDigits and <= ClientRules.PhoneMaxDigits
               && digits.All(c => c is >= '0' and <= '9');
    }

    public static string? NormalizeOptionalText(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static string? NormalizeSearchText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var normalized = CollapseSpaces(NormalizePersianLetters(NormalizeDigits(value)));

        return normalized.Length == 0 ? null : normalized;
    }

    public static ClientData ToData(IClientInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        return new ClientData(
            NormalizeName(input.FirstName),
            NormalizeName(input.LastName),
            NormalizeNationalId(input.NationalId),
            NormalizePhone(input.PhoneNumber),
            NormalizeOptionalText(input.Email),
            NormalizeOptionalText(input.Address),
            NormalizeOptionalText(input.Notes));
    }
}
