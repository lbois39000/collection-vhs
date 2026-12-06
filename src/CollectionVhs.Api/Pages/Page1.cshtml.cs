using CollectionVhs.Api.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CollectionVhs.Api.Pages;

[Authorize]
public sealed class Page1Model(CatalogData catalog) : PageModel
{
    public int FilmCount => catalog.Films.Count;
}
