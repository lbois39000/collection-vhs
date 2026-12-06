using CollectionVhs.Api.Data.Migrations;
using CollectionVhs.Api.Pages;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Xunit;

namespace CollectionVhs.Api.Tests.Pages;

public sealed class CatalogSeedNavigationTests
{
    [Fact]
    public void Seeded_films_all_fit_on_the_generated_category_pages()
    {
        var inserts = new AddFilmCatalog().UpOperations.OfType<InsertDataOperation>().ToList();
        var categoryInsert = inserts.Single(insert => insert.Table == "Categories");
        var filmInsert = inserts.Single(insert => insert.Table == "Films");
        var categories = Enumerable.Range(0, categoryInsert.Values.GetLength(0))
            .ToDictionary(
                row => Assert.IsType<int>(categoryInsert.Values[row, 0]),
                row => Assert.IsType<string>(categoryInsert.Values[row, 1]));
        var counts = Enumerable.Range(0, filmInsert.Values.GetLength(0))
            .GroupBy(row => categories[Assert.IsType<int>(filmInsert.Values[row, 3])])
            .ToDictionary(group => group.Key, group => group.Count());
        var pages = CatalogSlidePages.CreatePages(counts);

        Assert.Equal(84, counts.Values.Sum());
        foreach (var (category, count) in counts)
        {
            var offsets = pages.Where(page => page.CategoryName == category)
                .Select(page => page.Offset);
            Assert.Equal(Enumerable.Range(0, (count + 3) / 4).Select(index => index * 4), offsets);
        }
    }
}
