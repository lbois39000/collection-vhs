using CollectionVhs.Api.Data.Migrations;
using CollectionVhs.Api.Data;
using CollectionVhs.Api.Models;
using CollectionVhs.Api.Pages;
using CollectionVhs.Api.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System.Net;
using System.Text.RegularExpressions;
using Xunit;

namespace CollectionVhs.Api.Tests.Pages;

[Collection("CatalogIntegration")]
public sealed class CatalogSeedNavigationTests
{
    [Fact]
    public void Seeded_films_all_fit_on_the_generated_category_pages()
    {
        var inserts = new AddFilmCatalog().UpOperations.OfType<InsertDataOperation>().ToList();
        var categoryInsert = inserts.Single(insert => insert.Table == "Categories");
        var filmInsert = inserts.Single(insert => insert.Table == "Films");
        var categories = Enumerable.Range(0, categoryInsert.Values.GetLength(0))
            .ToDictionary(
                row => Assert.IsType<int>(categoryInsert.Values[row, 0]),
                row => Assert.IsType<string>(categoryInsert.Values[row, 1]));
        var counts = Enumerable.Range(0, filmInsert.Values.GetLength(0))
            .GroupBy(row => categories[Assert.IsType<int>(filmInsert.Values[row, 3])])
            .ToDictionary(group => group.Key, group => group.Count());
        var pages = CatalogSlidePages.CreatePages(counts);

        Assert.Equal(84, counts.Values.Sum());
        Assert.Equal(25, pages.Count);
        foreach (var (category, count) in counts)
        {
            var offsets = pages.Where(page => page.CategoryName == category)
                .Select(page => page.Offset);
            Assert.Equal(Enumerable.Range(0, (count + 3) / 4).Select(index => index * 4), offsets);
        }
    }

    [Fact]
    public async Task Every_seeded_film_is_reachable_through_database_pages()
    {
        await using var factory = new CatalogWebApplicationFactory();
        await factory.EnsureSeededAsync();
        var inserts = new AddFilmCatalog().UpOperations.OfType<InsertDataOperation>().ToList();
        var categoryInsert = inserts.Single(insert => insert.Table == "Categories");
        var filmInsert = inserts.Single(insert => insert.Table == "Films");
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Films.RemoveRange(db.Films);
            db.Categories.RemoveRange(db.Categories);
            await db.SaveChangesAsync();
            foreach (var row in Enumerable.Range(0, categoryInsert.Values.GetLength(0)))
            {
                db.Categories.Add(new FilmCategory
                {
                    Id = Assert.IsType<int>(categoryInsert.Values[row, 0]),
                    Name = Assert.IsType<string>(categoryInsert.Values[row, 1])
                });
            }
            foreach (var row in Enumerable.Range(0, filmInsert.Values.GetLength(0)))
            {
                db.Films.Add(new Film
                {
                    Id = Assert.IsType<int>(filmInsert.Values[row, 0]),
                    Title = Assert.IsType<string>(filmInsert.Values[row, 1]),
                    Price = (decimal?)filmInsert.Values[row, 2],
                    CategoryId = Assert.IsType<int>(filmInsert.Values[row, 3])
                });
            }
            await db.SaveChangesAsync();
        }

        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        client.DefaultRequestHeaders.Add(IntegrationTestAuthenticationHandler.AuthenticationHeader, "true");
        var titles = new List<string>();
        for (var pageNumber = 2; pageNumber <= 26; pageNumber++)
        {
            var response = await client.GetAsync($"/Page{pageNumber}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
            titles.AddRange(Regex.Matches(html, "<h2 class=\"film-title\">(.*?)</h2>")
                .Select(match => match.Groups[1].Value));
        }

        var expected = Enumerable.Range(0, filmInsert.Values.GetLength(0))
            .Select(row => Assert.IsType<string>(filmInsert.Values[row, 1]))
            .OrderBy(title => title);
        Assert.Equal(84, titles.Count);
        Assert.Equal(expected, titles.OrderBy(title => title));
        var notes = await client.GetAsync("/Page27");
        Assert.Equal(HttpStatusCode.OK, notes.StatusCode);
        Assert.Contains("Notes sur le catalogue", await notes.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Legacy_image_references_load_local_files_but_do_not_allow_nested_paths()
    {
        await using var factory = new CatalogWebApplicationFactory();
        await factory.EnsureSeededAsync();
        var fileName = $"{Guid.NewGuid():N}.jpg";
        var filePath = Path.Combine(Path.GetTempPath(), fileName);
        var imageBytes = new byte[] { 1, 2, 3 };
        try
        {
            await File.WriteAllBytesAsync(filePath, imageBytes);
            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                (await db.Films.FindAsync(2))!.ImageBlobName = $"imports/images-vhs-2026-12-04/{fileName}";
                (await db.Films.FindAsync(3))!.ImageBlobName = "imports/images-vhs-2026-12-04/../secret.jpg";
                await db.SaveChangesAsync();
            }

            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
            client.DefaultRequestHeaders.Add(IntegrationTestAuthenticationHandler.AuthenticationHeader, "true");
            var html = WebUtility.HtmlDecode(await client.GetStringAsync("/Page2"));
            Assert.Contains($"src=\"/api/images/{fileName}\"", html);
            Assert.DoesNotContain("secret.jpg", html);
            Assert.Contains("film-artwork-placeholder", html);
            var response = await client.GetAsync($"/api/images/{fileName}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(imageBytes, await response.Content.ReadAsByteArrayAsync());
        }
        finally
        {
            File.Delete(filePath);
        }
    }
}
