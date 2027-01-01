namespace Vikilaw.Application.Abstractions.Storage;

/// <summary>Private object storage for file contents. All members throw <see cref="Common.Exceptions.FileStorageException"/> on failure.</summary>
public interface IFileStorage
{
    Task SaveAsync(string storageKey, Stream content, string contentType, CancellationToken cancellationToken = default);

    /// <returns>The object content, or <c>null</c> when the object does not exist.</returns>
    Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default);

    Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default);
}
