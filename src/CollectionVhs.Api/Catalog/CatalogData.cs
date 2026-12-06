using System.Text.Json;

namespace CollectionVhs.Api.Catalog;

public sealed record CatalogFilm
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required string Category { get; init; }
    public decimal? Price { get; init; }
    public int? ReleaseYear { get; init; }
    public string? Director { get; init; }
    public string? CastMembers { get; init; }
    public string? ImageBlobName { get; init; }
}

public sealed class CatalogData
{
    public IReadOnlyList<CatalogFilm> Films { get; }

    private CatalogData(List<CatalogFilm> films) => Films = films.AsReadOnly();

    public static CatalogData Load()
    {
        using var stream = typeof(CatalogData).Assembly.GetManifestResourceStream(
            "CollectionVhs.Api.Catalog.films.json")
            ?? throw new InvalidOperationException("The embedded catalog is missing.");
        var films = JsonSerializer.Deserialize<List<CatalogFilm>>(stream)
            ?? throw new InvalidOperationException("The embedded catalog is empty.");
        if (films.Count == 0 ||
            films.Any(film => film.Id <= 0 || string.IsNullOrWhiteSpace(film.Title) ||
                              string.IsNullOrWhiteSpace(film.Category)) ||
            films.Select(film => film.Id).Distinct().Count() != films.Count)
        {
            throw new InvalidOperationException("The embedded catalog contains invalid films.");
        }

        return new CatalogData(films);
    }
}
