using CollectionVhs.Api.Images;
using Xunit;

namespace CollectionVhs.Api.Tests.Images;

public sealed class ImageFilePolicyTests
{
    [Theory]
    [InlineData("Diapo2/images/film.jpg", true)]
    [InlineData("film.png", true)]
    [InlineData("../secret.jpg", false)]
    [InlineData("images/../secret.jpg", false)]
    [InlineData("/images/film.jpg", false)]
    [InlineData(@"images\film.jpg", false)]
    [InlineData("", false)]
    public void Blob_names_must_be_safe_relative_paths(string blobName, bool expected)
    {
        Assert.Equal(expected, ImageFilePolicy.IsValidBlobName(blobName));
    }

    [Theory]
    [InlineData("Diapo2/images/film.jpg", "image/jpeg")]
    [InlineData("Diapo2/images/film.webp", "image/webp")]
    [InlineData("Diapo2/images/film.exe", null)]
    public void Content_type_can_be_inferred_only_for_supported_image_extensions(
        string blobName,
        string? expectedContentType)
    {
        var supported = ImageFilePolicy.TryGetContentTypeFromBlobName(
            blobName,
            out var contentType);

        Assert.Equal(expectedContentType is not null, supported);
        if (expectedContentType is not null)
        {
            Assert.Equal(expectedContentType, contentType);
        }
    }
}
