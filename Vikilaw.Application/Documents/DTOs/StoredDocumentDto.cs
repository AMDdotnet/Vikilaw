namespace Vikilaw.Application.Documents.DTOs;

public sealed record StoredDocumentDto(string OriginalFileName, string ContentType, string StorageKey);
