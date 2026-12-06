using CollectionVhs.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CollectionVhs.Api.Pages;

[Authorize]
public sealed class Page1Model(ApplicationDbContext db) : PageModel
{
    public int FilmCount { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        FilmCount = await db.Films.CountAsync(cancellationToken);
}
