using System.Security.Cryptography;
using Vikilaw.Application.Abstractions.CurrentUser;
using Vikilaw.Application.Abstractions.Persistence;
using Vikilaw.Application.Abstractions.Storage;
using Vikilaw.Application.Common;
using Vikilaw.Application.Common.Exceptions;
using Vikilaw.Domain.Entities;

namespace Vikilaw.Application.Documents.Commands;

public sealed class UploadDocumentCommandHandler(
    ICurrentLawyer currentLawyer,
    IDocumentStore store,
    IFileStorage storage,
    TimeProvider timeProvider)
{
    private const int BufferSize = 81920;

    public async Task<Result> HandleAsync(
        UploadDocumentCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var fileName = DocumentInputNormalizer.NormalizeFileName(command.FileName);
        var description = DocumentInputNormalizer.NormalizeDescription(command.Description);

        if (Validate(command.MatterId, fileName, description) is { } error)
        {
            return Result.Failure(error);
        }

        var lawyerId = await currentLawyer.GetLawyerIdAsync(cancellationToken);

        // Buffer to disk (not memory): needed for hashing, inspection and a seekable upload stream.
        await using var buffer = new FileStream(
            Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()),
            FileMode.CreateNew,
            FileAccess.ReadWrite,
            FileShare.None,
            BufferSize,
            FileOptions.Asynchronous | FileOptions.DeleteOnClose);

        var hash = await CopyAndHashAsync(command.Content, buffer, cancellationToken);

        if (hash is null)
        {
            return Result.Failure(DocumentMessages.TooLarge);
        }

        var size = buffer.Length;

        if (size == 0)
        {
            return Result.Failure(DocumentMessages.Empty);
        }

        if (!await DocumentFileTypes.MatchesContentAsync(fileName, buffer, cancellationToken))
        {
            return Result.Failure(DocumentMessages.ContentMismatch);
        }

        var check = await store.CheckCanAddAsync(lawyerId, command.MatterId, hash, cancellationToken);

        if (check != DocumentWriteOutcome.Success)
        {
            return Failure(check);
        }

        var documentId = Guid.CreateVersion7();

        var document = new Document
        {
            Id = documentId,
            LawyerId = lawyerId,
            MatterId = command.MatterId,
            OriginalFileName = fileName,
            StorageKey = $"lawyers/{lawyerId:N}/matters/{command.MatterId:N}/{documentId:N}",
            ContentType = DocumentFileTypes.GetContentType(fileName),
            SizeBytes = size,
            Hash = hash,
            Description = description,
            UploadedAtUtc = timeProvider.GetUtcNow(),
        };

        try
        {
            buffer.Position = 0;
            await storage.SaveAsync(document.StorageKey, buffer, document.ContentType, cancellationToken);
        }
        catch (FileStorageException)
        {
            return Result.Failure(DocumentMessages.StorageUnavailable);
        }

        DocumentWriteOutcome outcome;

        try
        {
            outcome = await store.AddAsync(document, cancellationToken);
        }
        catch
        {
            // The commit result may be unknown; remove the object only if no row references it.
            if (!await store.ExistsAsync(lawyerId, documentId, CancellationToken.None))
            {
                await TryDeleteAsync(document.StorageKey);
            }

            throw;
        }

        if (outcome != DocumentWriteOutcome.Success)
        {
            await TryDeleteAsync(document.StorageKey);
            return Failure(outcome);
        }

        return Result.Success();
    }

    private static string? Validate(Guid matterId, string fileName, string? description)
    {
        if (matterId == Guid.Empty)
        {
            return DocumentMessages.MatterNotFound;
        }

        if (fileName.Length == 0)
        {
            return DocumentMessages.FileNameRequired;
        }

        if (fileName.Length > DocumentRules.FileNameMaxLength)
        {
            return DocumentMessages.FileNameTooLong;
        }

        if (!DocumentFileTypes.IsAllowedExtension(fileName))
        {
            return DocumentMessages.ExtensionNotAllowed;
        }

        return description?.Length > DocumentRules.DescriptionMaxLength
            ? DocumentMessages.DescriptionTooLong
            : null;
    }

    private static Result Failure(DocumentWriteOutcome outcome) =>
        Result.Failure(outcome == DocumentWriteOutcome.NotFound
            ? DocumentMessages.MatterNotFound
            : DocumentMessages.For(outcome)!);

    /// <returns>The SHA-256 hex digest, or <c>null</c> when the content exceeds the size limit.</returns>
    private static async Task<string?> CopyAndHashAsync(
        Stream source,
        Stream destination,
        CancellationToken cancellationToken)
    {
        using var hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var chunk = new byte[BufferSize];
        long total = 0;
        int read;

        while ((read = await source.ReadAsync(chunk, cancellationToken)) > 0)
        {
            total += read;

            if (total > DocumentRules.MaxSizeBytes)
            {
                return null;
            }

            hasher.AppendData(chunk, 0, read);
            await destination.WriteAsync(chunk.AsMemory(0, read), cancellationToken);
        }

        await destination.FlushAsync(cancellationToken);

        return Convert.ToHexStringLower(hasher.GetHashAndReset());
    }

    // Best effort: an orphaned object is harmless, and must not hide the original outcome.
    private async Task TryDeleteAsync(string storageKey)
    {
        try
        {
            await storage.DeleteAsync(storageKey, CancellationToken.None);
        }
        catch (FileStorageException)
        {
            // Logged by the storage implementation.
        }
    }
}
