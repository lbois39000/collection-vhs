namespace CollectionVhs.Api.Images;

public sealed class LocalImageStorage : IImageStorage
{
    private readonly string _directory;

    public LocalImageStorage(string directory)
    {
        _directory = directory;
        Directory.CreateDirectory(_directory);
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
