using CollectionVhs.Api.Data;
using CollectionVhs.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace CollectionVhs.Api.Tests.Data;

public sealed class FilmCatalogModelTests
{
    [Fact]
    public void Films_and_categories_have_a_required_category_relation_and_nullable_price()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseMySQL("Server=localhost;Database=collection_vhs;User Id=test;Password=test;")
            .Options;

        using var context = new ApplicationDbContext(options);
        var film = context.Model.FindEntityType(typeof(Film));
        var category = context.Model.FindEntityType(typeof(FilmCategory));
        var price = film?.FindProperty(nameof(Film.Price));
        var releaseYear = film?.FindProperty(nameof(Film.ReleaseYear));
        var director = film?.FindProperty(nameof(Film.Director));
        var castMembers = film?.FindProperty(nameof(Film.CastMembers));
        var imageBlobName = film?.FindProperty(nameof(Film.ImageBlobName));
        var categoryForeignKey = Assert.Single(film!.GetForeignKeys());

        Assert.Equal("Films", film.GetTableName());
        Assert.Equal("Categories", category?.GetTableName());
        Assert.Equal(255, film.FindProperty(nameof(Film.Title))?.GetMaxLength());
        Assert.True(price?.IsNullable);
        Assert.Equal(10, price?.GetPrecision());
        Assert.Equal(2, price?.GetScale());
        Assert.True(releaseYear?.IsNullable);
        Assert.True(director?.IsNullable);
        Assert.Equal(255, director?.GetMaxLength());
        Assert.True(castMembers?.IsNullable);
        Assert.Equal(500, castMembers?.GetMaxLength());
        Assert.True(imageBlobName?.IsNullable);
        Assert.Equal(512, imageBlobName?.GetMaxLength());
        Assert.Equal(category, categoryForeignKey.PrincipalEntityType);
        Assert.False(categoryForeignKey.Properties.Single().IsNullable);
        Assert.Equal(DeleteBehavior.Restrict, categoryForeignKey.DeleteBehavior);
        Assert.Contains(category!.GetIndexes(), index => index.IsUnique);
    }
}
