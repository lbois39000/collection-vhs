using CollectionVhs.Api.Data;
using CollectionVhs.Api.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CollectionVhs.Api.Tests.Data;

public sealed class ApplicationDbContextTests
{
    [Fact]
    public void Identity_user_maps_to_users_table_with_name_column()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseMySQL("Server=localhost;Database=collection_vhs;User Id=test;Password=test;")
            .Options;

        using var context = new ApplicationDbContext(options);
        var user = context.Model.FindEntityType(typeof(ApplicationUser));

        Assert.Equal("Users", user?.GetTableName());
        Assert.Equal(120, user?.FindProperty(nameof(ApplicationUser.Name))?.GetMaxLength());
    }
}
