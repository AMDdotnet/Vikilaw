using Vikilaw.Domain.Enums;

namespace Vikilaw.Domain.Entities;

public class Matter
{
    public Guid Id { get; set; }
    public Guid LawyerId { get; set; }
    public string ArchiveNumber { get; set; } = null!;
    public string CaseNumber { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string? Subject { get; set; }
    public MatterStatus Status { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public DateTimeOffset? ClosedAtUtc { get; set; }
    public DateTimeOffset? ArchivedAtUtc { get; set; }
}
