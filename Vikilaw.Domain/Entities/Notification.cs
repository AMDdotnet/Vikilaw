using Vikilaw.Domain.Enums;

namespace Vikilaw.Domain.Entities;

public class Notification
{
    public Guid Id { get; set; }
    public Guid LawyerId { get; set; }
    public Guid ReminderId { get; set; }
    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? ReadAtUtc { get; set; }
}
