using Vikilaw.Domain.Enums;

namespace Vikilaw.Application.Matters;

public sealed record MatterClientInput(Guid ClientId, string? RoleInMatter, string? Notes);

public interface IMatterInput
{
    string ArchiveNumber { get; }

    string CaseNumber { get; }

    string Title { get; }

    string? Subject { get; }

    string? Description { get; }

    MatterStatus Status { get; }

    IReadOnlyList<MatterClientInput> Clients { get; }
}
