using Vikilaw.Domain.Enums;

namespace Vikilaw.Application.Matters;

/// <summary>موکلِ متصل به پرونده در ورودی ثبت/ویرایش. LawyerId عمداً وجود ندارد.</summary>
public sealed record MatterClientInput(Guid ClientId, string? RoleInMatter, string? Notes);

public interface IMatterInput
{
    string InternalNumber { get; }

    string? CourtCaseNumber { get; }

    string Title { get; }

    string? Subject { get; }

    string? Description { get; }

    MatterStatus Status { get; }

    IReadOnlyList<MatterClientInput> Clients { get; }
}
