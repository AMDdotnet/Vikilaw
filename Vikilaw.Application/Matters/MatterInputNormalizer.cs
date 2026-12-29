using Vikilaw.Application.Clients;
using Vikilaw.Application.Matters.DTOs;

namespace Vikilaw.Application.Matters;

public static class MatterInputNormalizer
{
    public static string NormalizeNumber(string? value) =>
        ClientInputNormalizer.CollapseSpaces(ClientInputNormalizer.NormalizeDigits(value ?? string.Empty));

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
            NormalizeNumber(input.ArchiveNumber),
            NormalizeNumber(input.CaseNumber),
            ClientInputNormalizer.NormalizeName(input.Title),
            NormalizeOptionalName(input.Subject),
            ClientInputNormalizer.NormalizeOptionalText(input.Description),
            input.Status,
            links);
    }
}
