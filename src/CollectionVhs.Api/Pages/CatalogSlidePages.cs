namespace CollectionVhs.Api.Pages;

public sealed record CatalogSlideDefinition(int PageNumber, string CategoryName, int Offset);

public static class CatalogSlidePages
{
    public const int PageSize = 4;

    private static readonly string[] CategoryOrder =
    [
        "Aventures et épopées", "Action", "Science-fiction", "Fantastique",
        "Thrillers et films policiers", "Horreur", "Drames", "Comédies dramatiques",
        "Comédies", "Animation", "Séries et spectacles"
    ];

    public static IReadOnlyList<CatalogSlideDefinition> CreatePages(
        IReadOnlyDictionary<string, int> categoryCounts)
    {
        var categories = CategoryOrder
            .Concat(categoryCounts.Keys.Except(CategoryOrder).OrderBy(name => name, StringComparer.Ordinal));
        var pages = new List<CatalogSlideDefinition>();
        foreach (var category in categories)
        {
            if (!categoryCounts.TryGetValue(category, out var count))
            {
                continue;
            }

            for (var offset = 0; offset < count; offset += PageSize)
            {
                pages.Add(new CatalogSlideDefinition(pages.Count + 2, category, offset));
            }
        }

        return pages;
    }
}
