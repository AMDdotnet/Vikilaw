using Vikilaw.Domain.Enums;

namespace Vikilaw.Domain.Entities;

public class Matter
{
    public Guid Id { get; set; }
    public Guid LawyerId { get; set; }
    public string InternalNumber { get; set; } = null!;
    public string? CourtCaseNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Subject { get; set; }
    public MatterStatus Status { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? UpdateAtUtc { get; set; }
    public DateTimeOffset? ClosedAtUtc { get; set; }
}
