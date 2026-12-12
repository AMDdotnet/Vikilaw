namespace Vikilaw.Domain.Entities;

public class Document
{
    public Guid Id { get; set; }
    public Guid LawyerId { get; set; }
    public Guid MatterId { get; set; }
    public string OriginalFileName { get; set; } = null!;
    public string StorageKey { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public long SizeBytes { get; set; }
    public string? Hash { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset UploadedAtUtc { get; set; }
    public DateTimeOffset? ArchivedAtUtc { get; set; }
}
