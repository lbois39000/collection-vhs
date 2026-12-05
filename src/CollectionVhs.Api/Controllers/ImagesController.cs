using CollectionVhs.Api.Images;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollectionVhs.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/images")]
public sealed class ImagesController(IImageStorage imageStorage) : ControllerBase
{
    [HttpGet("{fileName}")]
    public IActionResult Get(string fileName)
    {
        var image = imageStorage.OpenRead(fileName);
        if (image is null)
        {
            return NotFound();
        }

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers["Cache-Control"] = "private, no-store";
        return File(image.Value.Content, image.Value.ContentType);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(ImageFilePolicy.MaxFileSizeBytes + ImageFilePolicy.MultipartOverheadBytes)]
    [ProducesResponseType<StoredImage>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<ActionResult<StoredImage>> Upload(
        [FromForm] IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new { error = "Choose a non-empty image file." });
        }

        if (file.Length > ImageFilePolicy.MaxFileSizeBytes)
        {
            return StatusCode(StatusCodes.Status413PayloadTooLarge,
                new { error = "Images must be 10 MiB or smaller." });
        }

        if (!ImageFilePolicy.TryGetExtension(file.ContentType, out _))
        {
            return BadRequest(new { error = "Only JPEG, PNG, GIF, and WebP images are supported." });
        }

        await using var content = file.OpenReadStream();
        var storedImage = await imageStorage.UploadAsync(
            content,
            file.ContentType,
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, storedImage);
    }
}
