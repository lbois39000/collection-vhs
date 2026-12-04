using CollectionVhs.Api.Data;
using CollectionVhs.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollectionVhs.Api.Pages;

[Authorize]
public sealed class Page2Model(ApplicationDbContext db) : PageModel
{
    public const int PageSize = 4;

    public IReadOnlyList<Film> Films { get; private set; } = Array.Empty<Film>();

    public IReadOnlyList<FilmCategory> Categories { get; private set; } = Array.Empty<FilmCategory>();

    public FilmCategory? CurrentCategory { get; private set; }

    public int CategoryId { get; private set; }

    public int CurrentPage { get; private set; } = 1;

    public int TotalPages { get; private set; }

    public int TotalFilms { get; private set; }

    public bool HasPreviousPage => CurrentPage > 1;

    public bool HasNextPage => CurrentPage < TotalPages;

    public async Task<IActionResult> OnGetAsync(
        int? categoryId,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return NotFound();
        }

        Categories = await db.Categories
            .AsNoTracking()
            .OrderBy(category => category.Id)
            .ToListAsync(cancellationToken);

        CurrentCategory = categoryId is null
            ? Categories.FirstOrDefault()
            : Categories.FirstOrDefault(category => category.Id == categoryId);
        if (CurrentCategory is null)
        {
            return categoryId is null ? Page() : NotFound();
        }

        CategoryId = CurrentCategory.Id;
        var filmsInCategory = db.Films.Where(film => film.CategoryId == CategoryId);
        TotalFilms = await filmsInCategory.CountAsync(cancellationToken);
        TotalPages = Math.Max(1, (int)Math.Ceiling(TotalFilms / (double)PageSize));
        if (page > TotalPages)
        {
            return NotFound();
        }

        CurrentPage = page;
        Films = await filmsInCategory
            .AsNoTracking()
            .OrderBy(film => film.ImageBlobName == null)
            .ThenBy(film => film.Id)
            .Skip((CurrentPage - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync(cancellationToken);

        return Page();
    }
}
