using CollectionVhs.Api.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CollectionVhs.Api.Pages;

public sealed record CatalogSlideViewModel(
    int PageNumber,
    int TotalPages,
    string CategoryName,
    IReadOnlyList<CatalogFilm> Films,
    int FirstItem,
    int LastItem,
    int TotalFilms)
{
    public string ItemRange => $"{FirstItem}–{LastItem} / {TotalFilms}";
}

public abstract class CatalogSlidePageModel(CatalogData catalog) : PageModel
{
    public CatalogSlideViewModel? Slide { get; private set; }
    public int PageNumber { get; private set; }
    public int TotalPages { get; private set; }

    protected IActionResult LoadSlide(int pageNumber)
    {
        var counts = catalog.Films.GroupBy(film => film.Category)
            .ToDictionary(group => group.Key, group => group.Count());
        var pages = CatalogSlidePages.CreatePages(counts);
        PageNumber = pageNumber;
        TotalPages = pages.Count + 2;

        if (pageNumber == TotalPages)
        {
            return Page();
        }

        var definition = pages.FirstOrDefault(page => page.PageNumber == pageNumber);
        if (definition is null)
        {
            return NotFound();
        }

        var films = catalog.Films
            .Where(film => film.Category == definition.CategoryName)
            .OrderBy(film => film.Id)
            .Skip(definition.Offset)
            .Take(CatalogSlidePages.PageSize)
            .ToList();

        Slide = new CatalogSlideViewModel(
            pageNumber, TotalPages, definition.CategoryName, films,
            definition.Offset + 1, definition.Offset + films.Count, counts[definition.CategoryName]);
        return Page();
    }
}

[Authorize]
public sealed class Page2Model(CatalogData catalog) : CatalogSlidePageModel(catalog)
{
    public IActionResult OnGet() => LoadSlide(2);
}

[Authorize]
public sealed class Page3Model(CatalogData catalog) : CatalogSlidePageModel(catalog)
{
    public IActionResult OnGet() => LoadSlide(3);
}

[Authorize]
public sealed class CatalogSlideRouteModel(CatalogData catalog) : CatalogSlidePageModel(catalog)
{
    public IActionResult OnGet(int pageNumber) => LoadSlide(pageNumber);
}
