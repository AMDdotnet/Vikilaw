using Vikilaw.Application.Clients;
using Vikilaw.Application.Matters.DTOs;

namespace Vikilaw.Application.Matters;

public static class MatterInputNormalizer
{
    /// <summary>ارقام فارسی/عربی به لاتین و حذف فاصله‌های اضافه؛ برای شماره‌ی داخلی و قضایی.</summary>
    public static string NormalizeNumber(string? value) =>
        ClientInputNormalizer.CollapseSpaces(ClientInputNormalizer.NormalizeDigits(value ?? string.Empty));

    public static string? NormalizeOptionalNumber(string? value)
    {
        var normalized = NormalizeNumber(value);

        return normalized.Length == 0 ? null : normalized;
    }

    public static string? NormalizeOptionalName(string? value)
    {
        var normalized = ClientInputNormalizer.NormalizeName(value);

        return normalized.Length == 0 ? null : normalized;
    }

    public static MatterData ToData(IMatterInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var links = input.Clients
            .Select(x => new MatterClientLink(
                x.ClientId,
                NormalizeOptionalName(x.RoleInMatter),
                ClientInputNormalizer.NormalizeOptionalText(x.Notes)))
            .ToList();

        return new MatterData(
            NormalizeNumber(input.InternalNumber),
            NormalizeOptionalNumber(input.CourtCaseNumber),
            ClientInputNormalizer.NormalizeName(input.Title),
            NormalizeOptionalName(input.Subject),
            ClientInputNormalizer.NormalizeOptionalText(input.Description),
            input.Status,
            links);
    }
}
