using Vikilaw.Domain.Enums;

namespace Vikilaw.Domain.Entities;

public class MatterEvent
{
    public Guid Id { get; set; }
    public Guid LawyerId { get; set; }
    public Guid? MatterId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public EventType Type { get; set; }
    public EventStatus Status { get; set; }
    public DateTimeOffset StartAtUtc { get; set; }
    public DateTimeOffset? EndAtUtc { get; set; }
    public string TimeZoneId { get; set; } = "UTC";
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
}
