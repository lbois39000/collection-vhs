using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace CollectionVhs.Api.Images;

public sealed class AzureBlobImageStorage : IImageStorage
{
    private readonly BlobContainerClient _containerClient;

    public AzureBlobImageStorage(BlobServiceClient blobServiceClient, string containerName)
    {
        _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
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

        await _containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

        var blobName = $"{Guid.NewGuid():N}{extension}";
        var blobClient = _containerClient.GetBlobClient(blobName);
        await blobClient.UploadAsync(
            content,
            new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
            },
            cancellationToken);

        return new StoredImage(blobName, contentType);
    }

    public async Task<StoredImageContent?> DownloadAsync(
        string blobName,
        CancellationToken cancellationToken)
    {
        if (!ImageFilePolicy.IsValidBlobName(blobName))
        {
            throw new ArgumentException("Invalid image blob name.", nameof(blobName));
        }

        var blobClient = _containerClient.GetBlobClient(blobName);

        try
        {
            var response = await blobClient.DownloadStreamingAsync(
                cancellationToken: cancellationToken);
            var contentType = response.Value.Details.ContentType;
            if (string.IsNullOrWhiteSpace(contentType) ||
                !ImageFilePolicy.TryGetExtension(contentType, out _))
            {
                if (!ImageFilePolicy.TryGetContentTypeFromBlobName(blobName, out var inferredContentType))
                {
                    await response.Value.Content.DisposeAsync();
                    throw new InvalidDataException("The stored blob is not a supported image.");
                }

                contentType = inferredContentType;
            }

            return new StoredImageContent(response.Value.Content, contentType);
        }
        catch (RequestFailedException exception) when (exception.Status == 404)
        {
            return null;
        }
    }
}
