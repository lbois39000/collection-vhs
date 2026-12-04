using CollectionVhs.Api.Pages;
using Xunit;

namespace CollectionVhs.Api.Tests.Pages;

public sealed class CatalogSlidePagesTests
{
    [Fact]
    public void Pages_cover_the_mockup_categories_and_all_95_films_in_order()
    {
        Assert.Equal(
            Enumerable.Range(CatalogSlidePages.FirstPage, 28),
            CatalogSlidePages.All.Select(page => page.PageNumber));
        Assert.Equal(95, CatalogSlidePages.All.Sum(page => page.ItemCount));

        Assert.Equal(
            new CatalogSlideDefinition(2, "Aventures et épopées", 0, 4, 10),
            CatalogSlidePages.All[0]);
        Assert.Equal(
            new CatalogSlideDefinition(3, "Aventures et épopées", 4, 4, 10),
            CatalogSlidePages.All[1]);
        Assert.Equal(
            new CatalogSlideDefinition(4, "Aventures et épopées", 8, 2, 10),
            CatalogSlidePages.All[2]);
        Assert.Equal(
            new CatalogSlideDefinition(29, "Séries et spectacles", 8, 3, 11),
            CatalogSlidePages.All[^1]);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(30)]
    [InlineData(31)]
    public void Page_map_excludes_the_cover_notes_and_out_of_range_pages(int pageNumber)
    {
        Assert.False(CatalogSlidePages.TryGetPage(pageNumber, out _));
    }
}
