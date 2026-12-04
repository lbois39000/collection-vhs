namespace CollectionVhs.Api.Pages;

public sealed record CatalogSlideDefinition(
    int PageNumber,
    string CategoryName,
    int Offset,
    int ItemCount,
    int CategoryFilmCount);

public static class CatalogSlidePages
{
    public const int PageSize = 4;
    public const int FirstPage = 2;
    public const int LastPage = 29;
    public const int TotalPageCount = 30;

    private static readonly (string CategoryName, int FilmCount)[] CategoryGroups =
    [
        ("Aventures et épopées", 10),
        ("Action", 9),
        ("Science-fiction", 11),
        ("Fantastique", 1),
        ("Thrillers et films policiers", 14),
        ("Horreur", 8),
        ("Drames", 11),
        ("Comédies dramatiques", 4),
        ("Comédies", 13),
        ("Animation", 3),
        ("Séries et spectacles", 11)
    ];

    public static IReadOnlyList<CatalogSlideDefinition> All { get; } = CreatePages();

    public static bool TryGetPage(int pageNumber, out CatalogSlideDefinition definition)
    {
        definition = All.FirstOrDefault(page => page.PageNumber == pageNumber)!;
        return definition is not null;
    }

    private static IReadOnlyList<CatalogSlideDefinition> CreatePages()
    {
        var pages = new List<CatalogSlideDefinition>();
        var pageNumber = FirstPage;

        foreach (var (categoryName, filmCount) in CategoryGroups)
        {
            for (var offset = 0; offset < filmCount; offset += PageSize)
            {
                pages.Add(new CatalogSlideDefinition(
                    pageNumber++,
                    categoryName,
                    offset,
                    Math.Min(PageSize, filmCount - offset),
                    filmCount));
            }
        }

        return pages.AsReadOnly();
    }
}
