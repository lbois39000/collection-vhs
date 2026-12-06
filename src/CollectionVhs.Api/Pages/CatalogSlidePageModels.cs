using CollectionVhs.Api.Data;
using CollectionVhs.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollectionVhs.Api.Pages;

public sealed record CatalogSlideViewModel(
    int PageNumber,
    int TotalPages,
    string CategoryName,
    IReadOnlyList<Film> Films,
    int FirstItem,
    int LastItem,
    int TotalFilms)
{
    public string ItemRange => $"{FirstItem}–{LastItem} / {TotalFilms}";
}

public abstract class CatalogSlidePageModel(ApplicationDbContext db) : PageModel
{
    public CatalogSlideViewModel? Slide { get; private set; }
    public int PageNumber { get; private set; }
    public int TotalPages { get; private set; }

    protected async Task<IActionResult> LoadSlideAsync(int pageNumber, CancellationToken cancellationToken)
    {
        var counts = await db.Films.GroupBy(film => film.Category.Name)
            .Select(group => new { Name = group.Key, Count = group.Count() })
            .ToDictionaryAsync(group => group.Name, group => group.Count, cancellationToken);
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

        var films = await db.Films.AsNoTracking()
            .Where(film => film.Category.Name == definition.CategoryName)
            .OrderBy(film => film.Id)
            .Skip(definition.Offset)
            .Take(CatalogSlidePages.PageSize)
            .ToListAsync(cancellationToken);

        Slide = new CatalogSlideViewModel(
            pageNumber, TotalPages, definition.CategoryName, films,
            definition.Offset + 1, definition.Offset + films.Count, counts[definition.CategoryName]);
        return Page();
    }
}

[Authorize]
public sealed class Page2Model(ApplicationDbContext db) : CatalogSlidePageModel(db)
{
    public Task<IActionResult> OnGetAsync(CancellationToken cancellationToken = default) =>
        LoadSlideAsync(2, cancellationToken);
}

[Authorize]
public sealed class Page3Model(ApplicationDbContext db) : CatalogSlidePageModel(db)
{
    public Task<IActionResult> OnGetAsync(CancellationToken cancellationToken = default) =>
        LoadSlideAsync(3, cancellationToken);
}

[Authorize]
public sealed class CatalogSlideRouteModel(ApplicationDbContext db) : CatalogSlidePageModel(db)
{
    public Task<IActionResult> OnGetAsync(int pageNumber, CancellationToken cancellationToken = default) =>
        LoadSlideAsync(pageNumber, cancellationToken);
}
