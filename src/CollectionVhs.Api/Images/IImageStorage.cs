namespace CollectionVhs.Api.Images;

public interface IImageStorage
{
    Task<StoredImage> UploadAsync(
        Stream content,
        string contentType,
        CancellationToken cancellationToken);
}
