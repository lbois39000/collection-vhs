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
}
