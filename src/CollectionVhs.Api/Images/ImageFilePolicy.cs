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
}
