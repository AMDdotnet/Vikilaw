namespace Vikilaw.Application.Matters.Commands;

public sealed record ArchiveMatterCommand(Guid MatterId);

public sealed record UnarchiveMatterCommand(Guid MatterId);
