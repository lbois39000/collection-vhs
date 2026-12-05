namespace CollectionVhs.Api.Images;

public sealed class LocalImageStorage : IImageStorage
{
    private readonly string _directory;

    public LocalImageStorage(string directory)
    {
        _directory = directory;
        Directory.CreateDirectory(_directory);
    }

    public (Stream Content, string ContentType)? OpenRead(string fileName)
    {
        if (fileName.IndexOfAny(['/', '\\']) >= 0)
        {
            return null;
        }

        var contentType = Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            _ => null
        };
        if (contentType is null)
        {
            return null;
        }

        try
        {
            return (File.OpenRead(Path.Combine(_directory, fileName)), contentType);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
    }

    public async Task<StoredImage> UploadAsync(
        Stream content,
        string contentType,
        CancellationToken cancellationToken)
    {
        if (!ImageFilePolicy.TryGetExtension(contentType, out var extension))
        {
            throw new ArgumentException("Unsupported image content type.", nameof(contentType));
        }

        var imageName = $"{Guid.NewGuid():N}{extension}";
        var imagePath = Path.Combine(_directory, imageName);
        var temporaryPath = $"{imagePath}.tmp";

        var file = new FileStream(
            temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            bufferSize: 81920, useAsync: true);
        try
        {
            await using (file)
            {
                await content.CopyToAsync(file, cancellationToken);
            }

            File.Move(temporaryPath, imagePath);
        }
        finally
        {
            File.Delete(temporaryPath);
        }

        return new StoredImage(imageName, contentType);
    }
}
