using System.Net;
using System.Text.RegularExpressions;
using CollectionVhs.Api.Catalog;
using CollectionVhs.Api.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CollectionVhs.Api.Tests.Pages;

public sealed class CatalogNavigationIntegrationTests : IClassFixture<CatalogWebApplicationFactory>, IAsyncLifetime
{
    private readonly CatalogWebApplicationFactory _factory;
    private HttpClient _client = null!;

    public CatalogNavigationIntegrationTests(CatalogWebApplicationFactory factory)
    {
        _factory = factory;
    }

    public async Task InitializeAsync()
    {
        await _factory.EnsureSeededAsync();
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        _client.DefaultRequestHeaders.Add(
            IntegrationTestAuthenticationHandler.AuthenticationHeader,
            "true");
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Page1_links_to_the_first_catalog_slide()
    {
        var html = await GetHtmlAsync("/Page1");

        Assert.Contains("84 titres classés par catégorie", html);
        Assert.Contains("href=\"/Page2\"", html);
        Assert.Contains("class=\"brand\" href=\"/Page1\"", html);
    }

    [Fact]
    public async Task Login_and_brand_link_reach_page1()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });
        var loginPage = await client.GetStringAsync("/Account/Login");
        var token = Regex.Match(loginPage,
            "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
        Assert.True(token.Success);

        var response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token.Groups[1].Value,
                ["Input.Email"] = "person@example.com",
                ["Input.Password"] = "ValidPass123!"
            }));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Page1", response.Headers.Location?.OriginalString);
        var page = await client.GetAsync("/Page1");
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        var html = await page.Content.ReadAsStringAsync();
        Assert.Contains("class=\"brand\" href=\"/Page1\"", html);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/collection-vhs/images/Titanic.jpg")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Page2")).StatusCode);
    }

    [Fact]
    public async Task Pages2_to4_show_ordered_adventure_films_and_adjacent_links()
    {
        var page2 = await GetHtmlAsync("/Page2");
        Assert.Contains("1492 : Christophe Colomb", page2);
        Assert.Contains("Indiana Jones et la Dernière Croisade", page2);
        Assert.Contains("1–4 / 9", page2);
        Assert.Contains("/collection-vhs/Diapo2/images/1492_Christophe_Colomb.jpg", page2);
        Assert.Contains("href=\"/Page3\"", page2);

        var page3 = await GetHtmlAsync("/Page3");
        Assert.Contains("Jurassic Park", page3);
        Assert.Contains("5–8 / 9", page3);
        Assert.Contains("href=\"/Page2\"", page3);
        Assert.Contains("href=\"/Page4\"", page3);

        var page4 = await GetHtmlAsync("/Page4");
        Assert.Contains("Le Monde perdu : Jurassic Park", page4);
        Assert.Contains("9–9 / 9", page4);
        Assert.Contains("href=\"/Page3\"", page4);
        Assert.Contains("href=\"/Page5\"", page4);
    }

    [Fact]
    public async Task Navigation_advances_to_the_next_category()
    {
        var page5 = await GetHtmlAsync("/Page5");

        Assert.Contains("Action", page5);
        Assert.Contains("58 minutes pour vivre", page5);
        Assert.Contains("L'Arme fatale 1 2 3 4", page5);
        Assert.Contains("1–4 / 8", page5);
        Assert.Contains("href=\"/Page4\"", page5);
        Assert.Contains("href=\"/Page6\"", page5);
    }

    [Fact]
    public async Task Last_slide_leads_to_notes_and_notes_link_back()
    {
        var page26 = await GetHtmlAsync("/Page26");
        Assert.Contains("Séries et spectacles", page26);
        Assert.Contains("Mister Bean", page26);
        Assert.Contains("href=\"/Page27\"", page26);

        var page27 = await GetHtmlAsync("/Page27");
        Assert.Contains("Notes sur le catalogue", page27);
        Assert.Contains("Prix non renseigné", page27);
        Assert.Contains("href=\"/Page26\"", page27);
    }

    [Fact]
    public async Task Protected_catalog_pages_redirect_anonymous_visitors_to_login()
    {
        using var anonymousClient = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        foreach (var path in new[] { "/Page1", "/Page2" })
        {
            var response = await anonymousClient.GetAsync(path);
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
        }
    }

    [Fact]
    public async Task Page_after_notes_is_not_a_valid_catalog_route()
    {
        var response = await _client.GetAsync("/Page28");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Every_embedded_film_is_reachable_without_a_catalog_database()
    {
        var titles = new List<string>();
        for (var pageNumber = 2; pageNumber <= 26; pageNumber++)
        {
            var html = await GetHtmlAsync($"/Page{pageNumber}");
            titles.AddRange(Regex.Matches(html, "<h2 class=\"film-title\">(.*?)</h2>")
                .Select(match => match.Groups[1].Value));
        }

        var expected = CatalogData.Load().Films.Select(film => film.Title).OrderBy(title => title);
        Assert.Equal(84, titles.Count);
        Assert.Equal(expected, titles.OrderBy(title => title));
    }

    private async Task<string> GetHtmlAsync(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }
}
