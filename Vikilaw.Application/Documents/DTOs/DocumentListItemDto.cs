namespace Vikilaw.Application.Documents.DTOs;

public sealed record DocumentListItemDto(
    Guid Id,
    string OriginalFileName,
    long SizeBytes,
    string? Description,
    DateTimeOffset UploadedAtUtc);
