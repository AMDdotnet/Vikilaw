namespace Vikilaw.Application.Documents.DTOs;

/// <summary>The caller owns <see cref="Content"/> and must dispose it.</summary>
public sealed record DocumentDownload(Stream Content, string FileName, string ContentType);
