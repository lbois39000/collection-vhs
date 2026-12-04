using CollectionVhs.Api.Data;
using CollectionVhs.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollectionVhs.Api.Pages;

public sealed record CatalogSlideViewModel(
    int PageNumber,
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
    public CatalogSlideViewModel Slide { get; private set; } = null!;

    protected async Task<IActionResult> LoadSlideAsync(
        int pageNumber,
        CancellationToken cancellationToken)
    {
        if (!CatalogSlidePages.TryGetPage(pageNumber, out var definition))
        {
            return NotFound();
        }

        var categoryFilms = db.Films
            .Where(film => film.Category.Name == definition.CategoryName);
        var totalFilms = await categoryFilms.CountAsync(cancellationToken);
        if (definition.Offset >= totalFilms)
        {
            return NotFound();
        }

        var films = await categoryFilms
            .AsNoTracking()
            .OrderBy(film => film.Id)
            .Skip(definition.Offset)
            .Take(CatalogSlidePages.PageSize)
            .ToListAsync(cancellationToken);

        if (films.Count == 0)
        {
            return NotFound();
        }

        Slide = new CatalogSlideViewModel(
            pageNumber,
            definition.CategoryName,
            films,
            definition.Offset + 1,
            definition.Offset + films.Count,
            totalFilms);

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
    public Task<IActionResult> OnGetAsync(
        int pageNumber,
        CancellationToken cancellationToken = default) =>
        LoadSlideAsync(pageNumber, cancellationToken);
}
