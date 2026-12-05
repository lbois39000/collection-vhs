using System.Net;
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

        Assert.Contains("95 titres classés par catégorie", html);
        Assert.Contains("href=\"/Page2\"", html);
    }

    [Fact]
    public async Task Pages2_to4_show_ordered_adventure_films_and_adjacent_links()
    {
        var page2 = await GetHtmlAsync("/Page2");
        Assert.Contains("Aventure 01", page2);
        Assert.Contains("Aventure 04", page2);
        Assert.Contains("1–4 / 10", page2);
        Assert.Contains("href=\"/Page3\"", page2);

        var page3 = await GetHtmlAsync("/Page3");
        Assert.Contains("Aventure 05", page3);
        Assert.Contains("Aventure 08", page3);
        Assert.Contains("5–8 / 10", page3);
        Assert.Contains("href=\"/Page2\"", page3);
        Assert.Contains("href=\"/Page4\"", page3);

        var page4 = await GetHtmlAsync("/Page4");
        Assert.Contains("Aventure 09", page4);
        Assert.Contains("Aventure 10", page4);
        Assert.Contains("9–10 / 10", page4);
        Assert.Contains("href=\"/Page3\"", page4);
        Assert.Contains("href=\"/Page5\"", page4);
    }

    [Fact]
    public async Task Navigation_advances_to_the_next_category()
    {
        var page5 = await GetHtmlAsync("/Page5");

        Assert.Contains("Action", page5);
        Assert.Contains("Action 01", page5);
        Assert.Contains("Action 04", page5);
        Assert.Contains("1–4 / 9", page5);
        Assert.Contains("href=\"/Page4\"", page5);
        Assert.Contains("href=\"/Page6\"", page5);
    }

    [Fact]
    public async Task Page29_leads_to_notes_and_page30_links_back()
    {
        var page29 = await GetHtmlAsync("/Page29");

        Assert.Contains("Séries et spectacles", page29);
        Assert.Contains("Série 09", page29);
        Assert.Contains("Série 11", page29);
        Assert.Contains("9–11 / 11", page29);
        Assert.Contains("href=\"/Page28\"", page29);
        Assert.Contains("href=\"/Page30\"", page29);

        var page30 = await GetHtmlAsync("/Page30");
        Assert.Contains("Notes sur le catalogue", page30);
        Assert.Contains("Prix non renseigné", page30);
        Assert.Contains("href=\"/Page29\"", page30);
    }

    [Fact]
    public async Task Protected_catalog_pages_redirect_anonymous_visitors_to_login()
    {
        using var anonymousClient = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await anonymousClient.GetAsync("/Page2");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task Page31_is_not_a_valid_catalog_route()
    {
        var response = await _client.GetAsync("/Page31");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<string> GetHtmlAsync(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }
}
