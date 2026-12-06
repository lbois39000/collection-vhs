using System.Net;
using System.Text.RegularExpressions;
using CollectionVhs.Api.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CollectionVhs.Api.Tests.Pages;

[Collection("CatalogIntegration")]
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

        Assert.Contains("30 titres classés par catégorie", html);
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
        Assert.Contains("Aventure 01", page2);
        Assert.Contains("Aventure 04", page2);
        Assert.Contains("1–4 / 10", page2);
        Assert.Contains("/collection-vhs/Diapo2/images/1492_Christophe_Colomb.jpg", page2);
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
    public async Task Last_slide_leads_to_notes_and_notes_link_back()
    {
        var page10 = await GetHtmlAsync("/Page10");

        Assert.Contains("Séries et spectacles", page10);
        Assert.Contains("Série 09", page10);
        Assert.Contains("Série 11", page10);
        Assert.Contains("9–11 / 11", page10);
        Assert.Contains("href=\"/Page9\"", page10);
        Assert.Contains("href=\"/Page11\"", page10);

        var page11 = await GetHtmlAsync("/Page11");
        Assert.Contains("Notes sur le catalogue", page11);
        Assert.Contains("Prix non renseigné", page11);
        Assert.Contains("href=\"/Page10\"", page11);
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
        var response = await _client.GetAsync("/Page12");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<string> GetHtmlAsync(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }
}
