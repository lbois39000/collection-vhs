using CollectionVhs.Api.Pages;
using Xunit;

namespace CollectionVhs.Api.Tests.Pages;

public sealed class CatalogSlidePagesTests
{
    [Fact]
    public void Pages_use_actual_category_counts_and_skip_missing_categories()
    {
        var counts = new Dictionary<string, int>
        {
            ["Aventures et épopées"] = 9,
            ["Action"] = 8,
            ["Séries et spectacles"] = 6
        };

        var pages = CatalogSlidePages.CreatePages(counts);

        Assert.Equal(7, pages.Count);
        Assert.Equal(new CatalogSlideDefinition(2, "Aventures et épopées", 0), pages[0]);
        Assert.Equal(new CatalogSlideDefinition(4, "Aventures et épopées", 8), pages[2]);
        Assert.Equal(new CatalogSlideDefinition(5, "Action", 0), pages[3]);
        Assert.Equal(new CatalogSlideDefinition(8, "Séries et spectacles", 4), pages[6]);
    }
}
