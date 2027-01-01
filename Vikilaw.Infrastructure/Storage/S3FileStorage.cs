using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vikilaw.Application.Abstractions.Storage;
using Vikilaw.Application.Common.Exceptions;

namespace Vikilaw.Infrastructure.Storage;

/// <summary>Stores objects in a private bucket of any S3-compatible service. No public URLs are issued.</summary>
internal sealed class S3FileStorage(IOptions<S3StorageOptions> options, ILogger<S3FileStorage> logger)
    : IFileStorage, IDisposable
{
    private readonly S3StorageOptions settings = options.Value;
    private readonly Lock clientLock = new();
    private AmazonS3Client? client;

    public async Task SaveAsync(
        string storageKey,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var request = new PutObjectRequest
        {
            BucketName = settings.BucketName,
            Key = storageKey,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false,
        };

        try
        {
            await GetClient().PutObjectAsync(request, cancellationToken);
        }
        catch (Exception exception) when (IsStorageFailure(exception, cancellationToken))
        {
            throw Failure(exception, "save", storageKey);
        }
    }

    public async Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await GetClient().GetObjectAsync(settings.BucketName, storageKey, cancellationToken);

            return response.ResponseStream;
        }
        catch (AmazonS3Exception exception) when (exception.ErrorCode == "NoSuchKey")
        {
            logger.LogError(exception, "Stored object {StorageKey} is missing.", storageKey);
            return null;
        }
        catch (Exception exception) when (IsStorageFailure(exception, cancellationToken))
        {
            throw Failure(exception, "read", storageKey);
        }
    }

    public async Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        try
        {
            await GetClient().DeleteObjectAsync(settings.BucketName, storageKey, cancellationToken);
        }
        catch (Exception exception) when (IsStorageFailure(exception, cancellationToken))
        {
            throw Failure(exception, "delete", storageKey);
        }
    }

    public void Dispose() => client?.Dispose();

    // Created on first use so that missing storage settings do not prevent the rest of the app from running.
    private AmazonS3Client GetClient()
    {
        lock (clientLock)
        {
            if (client is not null)
            {
                return client;
            }

            if (string.IsNullOrWhiteSpace(settings.ServiceUrl)
                || string.IsNullOrWhiteSpace(settings.BucketName)
                || string.IsNullOrWhiteSpace(settings.AccessKey)
                || string.IsNullOrWhiteSpace(settings.SecretKey))
            {
                logger.LogError("File storage is not configured. Check the '{Section}' section.", S3StorageOptions.SectionName);
                throw new FileStorageException("File storage is not configured.");
            }

            var config = new AmazonS3Config
            {
                ServiceURL = settings.ServiceUrl,
                AuthenticationRegion = settings.Region,
                ForcePathStyle = settings.ForcePathStyle,
                // Many S3-compatible servers do not support the newer default checksums.
                RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
                ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED,
            };

            return client = new AmazonS3Client(
                new BasicAWSCredentials(settings.AccessKey, settings.SecretKey),
                config);
        }
    }

    private static bool IsStorageFailure(Exception exception, CancellationToken cancellationToken) =>
        !cancellationToken.IsCancellationRequested
        && exception is AmazonServiceException or AmazonClientException or HttpRequestException
            or IOException or TaskCanceledException or UriFormatException;

    private FileStorageException Failure(Exception exception, string operation, string storageKey)
    {
        logger.LogError(exception, "File storage {Operation} failed for {StorageKey}.", operation, storageKey);

        return new FileStorageException($"File storage {operation} failed.", exception);
    }
}
