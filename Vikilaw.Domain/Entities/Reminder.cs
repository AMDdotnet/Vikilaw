using Vikilaw.Domain.Enums;

namespace Vikilaw.Domain.Entities;

public class Reminder
{
    public Guid Id { get; set; }
    public Guid LawyerId { get; set; }
    public Guid EventId { get; set; }
    public DateTimeOffset TriggerAtUtc { get; set; }
    public ReminderStatus Status { get; set; }
    public DateTimeOffset? ProcessedAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}
