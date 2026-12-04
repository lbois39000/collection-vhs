namespace CollectionVhs.Api.Models;

public sealed class FilmCategory
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public ICollection<Film> Films { get; set; } = new List<Film>();
}
