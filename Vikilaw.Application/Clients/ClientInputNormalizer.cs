using Vikilaw.Application.Clients.DTOs;

namespace Vikilaw.Application.Clients;

/// <summary>
/// نرمال‌سازی ورودی موکل پیش از اعتبارسنجی و ذخیره/جست‌وجو:
/// تبدیل ارقام فارسی و عربی به لاتین، یکسان‌سازی «ی» و «ک» عربی و فارسی، و حذف فاصله‌های اضافه.
/// بدون این کار، جست‌وجو و تشخیص تکراری بودن قابل اعتماد نیست.
/// </summary>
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
            .Replace('\u064A', '\u06CC') // ي عربی -> ی
            .Replace('\u0649', '\u06CC') // ى (الف مقصوره) -> ی
            .Replace('\u0643', '\u06A9'); // ك عربی -> ک
    }

    /// <summary>حذف فاصله‌های ابتدا و انتها و تبدیل فاصله‌های پشت‌سرهم به یک فاصله.</summary>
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

    /// <summary>شماره‌ی تماس اختیاری: ارقام لاتین، بدون فاصله، خط تیره و پرانتز. خالی => null.</summary>
    public static string? NormalizePhone(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var normalized = NormalizeDigits(value.Trim());

        return new string(normalized.Where(c => c is not (' ' or '-' or '(' or ')')).ToArray());
    }

    /// <summary>
    /// اختیاری. در صورت وجود: یک + اختیاری در ابتدا و سپس ۷ تا ۱۵ رقم (حداکثر طول E.164).
    /// قالب خاص ایران عمداً الزام نشده است.
    /// </summary>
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

    /// <summary>متن جست‌وجو: ارقام و حروف نرمال‌شده و فاصله‌های یکسان؛ خالی => null.</summary>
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
