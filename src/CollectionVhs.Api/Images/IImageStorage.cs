namespace CollectionVhs.Api.Images;

public interface IImageStorage
{
    (Stream Content, string ContentType)? OpenRead(string fileName);

    Task<StoredImage> UploadAsync(
        Stream content,
        string contentType,
        CancellationToken cancellationToken);
}
