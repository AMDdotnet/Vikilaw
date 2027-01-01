using System.IO.Compression;

namespace Vikilaw.Application.Documents;

/// <summary>
/// Allow-list of uploadable file types. The content type is derived from the extension
/// (the browser-provided value is not trusted) and the file signature must match it.
/// </summary>
public static class DocumentFileTypes
{
    public const int HeaderLength = 12;

    private static readonly Dictionary<string, FileType> Types = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = new("application/pdf", h => h.StartsWith("%PDF-"u8)),
        [".jpg"] = new("image/jpeg", IsJpeg),
        [".jpeg"] = new("image/jpeg", IsJpeg),
        [".png"] = new("image/png", h => h.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A])),
        [".docx"] = new("application/vnd.openxmlformats-officedocument.wordprocessingml.document", IsZip, "word/"),
        [".xlsx"] = new("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", IsZip, "xl/"),
        [".zip"] = new("application/zip", IsZip),
        [".mp3"] = new("audio/mpeg", IsMp3),
        [".wav"] = new("audio/wav", h => h.Length >= 12 && h.StartsWith("RIFF"u8) && h[8..].StartsWith("WAVE"u8)),
        [".m4a"] = new("audio/mp4", h => h.Length >= 8 && h[4..].StartsWith("ftyp"u8)),
        [".aac"] = new("audio/aac", IsAac),
        [".ogg"] = new("audio/ogg", h => h.StartsWith("OggS"u8)),
        [".opus"] = new("audio/ogg", h => h.StartsWith("OggS"u8)),
        [".flac"] = new("audio/flac", h => h.StartsWith("fLaC"u8)),
        [".amr"] = new("audio/amr", h => h.StartsWith("#!AMR"u8)),
    };

    private delegate bool SignatureCheck(ReadOnlySpan<byte> header);

    /// <summary>Value for the <c>accept</c> attribute of the file input.</summary>
    public static string AcceptAttribute { get; } = string.Join(",", Types.Keys);

    public static bool IsAllowedExtension(string fileName) => Types.ContainsKey(Path.GetExtension(fileName));

    public static string GetContentType(string fileName) => Types[Path.GetExtension(fileName)].ContentType;

    /// <param name="content">A seekable stream holding the whole file.</param>
    public static async Task<bool> MatchesContentAsync(
        string fileName,
        Stream content,
        CancellationToken cancellationToken = default)
    {
        var type = Types[Path.GetExtension(fileName)];
        var header = new byte[HeaderLength];

        content.Position = 0;
        var read = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, cancellationToken);

        if (!type.Matches(header.AsSpan(0, read)))
        {
            return false;
        }

        if (type.RequiredZipFolder is null)
        {
            return true;
        }

        try
        {
            content.Position = 0;
            using var archive = new ZipArchive(content, ZipArchiveMode.Read, leaveOpen: true);

            return archive.GetEntry("[Content_Types].xml") is not null
                   && archive.Entries.Any(x => x.FullName.StartsWith(type.RequiredZipFolder, StringComparison.Ordinal));
        }
        catch (InvalidDataException)
        {
            return false;
        }
    }

    private static bool IsJpeg(ReadOnlySpan<byte> header) =>
        header.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]);

    private static bool IsZip(ReadOnlySpan<byte> header) =>
        header.StartsWith((ReadOnlySpan<byte>)[0x50, 0x4B, 0x03, 0x04]);

    // ID3 tag, or an MPEG audio frame sync with a non-reserved layer.
    private static bool IsMp3(ReadOnlySpan<byte> header) =>
        header.StartsWith("ID3"u8)
        || (header.Length >= 2 && header[0] == 0xFF && (header[1] & 0xE0) == 0xE0 && (header[1] & 0x06) != 0);

    // ADTS frame sync, optionally preceded by an ID3 tag.
    private static bool IsAac(ReadOnlySpan<byte> header) =>
        header.StartsWith("ID3"u8)
        || (header.Length >= 2 && header[0] == 0xFF && (header[1] & 0xF6) == 0xF0);

    private sealed record FileType(string ContentType, SignatureCheck Matches, string? RequiredZipFolder = null);
}
