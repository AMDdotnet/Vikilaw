namespace Vikilaw.Infrastructure.Storage;

public sealed class S3StorageOptions
{
    public const string SectionName = "Storage:S3";

    public string ServiceUrl { get; set; } = string.Empty;

    public string BucketName { get; set; } = string.Empty;

    public string Region { get; set; } = "us-east-1";

    /// <summary>Required by most self-hosted S3-compatible servers.</summary>
    public bool ForcePathStyle { get; set; } = true;

    public string AccessKey { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;
}
