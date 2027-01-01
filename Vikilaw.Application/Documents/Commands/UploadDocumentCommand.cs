namespace Vikilaw.Application.Documents.Commands;

/// <param name="Content">Read once, sequentially and asynchronously. Not disposed by the handler.</param>
public sealed record UploadDocumentCommand(Guid MatterId, string FileName, Stream Content, string? Description);
