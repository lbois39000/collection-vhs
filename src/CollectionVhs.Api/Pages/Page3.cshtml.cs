using CollectionVhs.Api.Data;
using CollectionVhs.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollectionVhs.Api.Pages;

[Authorize]
public sealed class Page3Model(ApplicationDbContext db) : PageModel
{
    private static readonly int[] FilmIds = [28, 47];

    public const string CategoryNameValue = "Aventures et épopées";

    public IReadOnlyList<Film> Films { get; private set; } = Array.Empty<Film>();

    public string CategoryName { get; private set; } = CategoryNameValue;

    public string ItemRange => "5–6 / 6";

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken = default)
    {
        var category = await db.Categories
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.Name == CategoryNameValue,
                cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        Films = await db.Films
            .AsNoTracking()
            .Where(film => film.CategoryId == category.Id && FilmIds.Contains(film.Id))
            .OrderBy(film => film.Id)
            .ToListAsync(cancellationToken);

        return Films.Count == FilmIds.Length ? Page() : NotFound();
    }
}
