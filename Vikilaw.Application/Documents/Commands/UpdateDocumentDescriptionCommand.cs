namespace Vikilaw.Application.Documents.Commands;

public sealed record UpdateDocumentDescriptionCommand(Guid DocumentId, string? Description);
