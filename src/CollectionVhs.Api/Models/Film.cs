namespace CollectionVhs.Api.Models;

public sealed class Film
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public decimal? Price { get; set; }

    public int? ReleaseYear { get; set; }

    public string? Director { get; set; }

    public string? CastMembers { get; set; }

    public string? ImageBlobName { get; set; }

    public int CategoryId { get; set; }

    public FilmCategory Category { get; set; } = null!;
}
