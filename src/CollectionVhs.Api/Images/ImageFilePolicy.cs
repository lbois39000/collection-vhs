namespace CollectionVhs.Api.Images;

public static class ImageFilePolicy
{
    public const long MaxFileSizeBytes = 10 * 1024 * 1024;
    public const long MultipartOverheadBytes = 64 * 1024;

    private static readonly IReadOnlyDictionary<string, string> ExtensionsByContentType =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["image/jpeg"] = ".jpg",
            ["image/png"] = ".png",
            ["image/gif"] = ".gif",
            ["image/webp"] = ".webp"
        };

    public static bool TryGetExtension(string? contentType, out string extension)
    {
        if (contentType is not null &&
            ExtensionsByContentType.TryGetValue(contentType, out var knownExtension))
        {
            extension = knownExtension;
            return true;
        }

        extension = string.Empty;
        return false;
    }

    public static bool TryGetContentTypeFromBlobName(string blobName, out string contentType)
    {
        var extension = Path.GetExtension(blobName);
        foreach (var (knownContentType, knownExtension) in ExtensionsByContentType)
        {
            if (string.Equals(extension, knownExtension, StringComparison.OrdinalIgnoreCase))
            {
                contentType = knownContentType;
                return true;
            }
        }

        contentType = string.Empty;
        return false;
    }

    public static bool IsValidBlobName(string? blobName) =>
        !string.IsNullOrWhiteSpace(blobName) &&
        !blobName.StartsWith('/') &&
        !blobName.Contains('\\') &&
        !blobName.Split('/').Any(segment => segment is "" or "." or "..");
}
