using System.Security.Claims;
using System.Text.Encodings.Web;
using CollectionVhs.Api.Data;
using CollectionVhs.Api.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CollectionVhs.Api.Tests.Infrastructure;

public sealed class CatalogWebApplicationFactory : WebApplicationFactory<Program>
{
    private const string ConnectionStringVariable = "ConnectionStrings__DefaultConnection";
    private const string BlobConnectionStringVariable = "AzureBlobStorage__ConnectionString";
    private const string TestConnectionString =
        "Server=localhost;Database=collection_vhs;User Id=test;Password=test;";
    private readonly string _databaseName = $"catalog-integration-{Guid.NewGuid():N}";
    private bool _isSeeded;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<ApplicationDbContext>();
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            services.AddDbContext<ApplicationDbContext>(
                options => options.UseInMemoryDatabase(_databaseName));

            services.AddAuthentication()
                .AddScheme<AuthenticationSchemeOptions, IntegrationTestAuthenticationHandler>(
                    IntegrationTestAuthenticationHandler.SchemeName,
                    _ => { });
            services.PostConfigure<AuthenticationOptions>(options =>
            {
                options.DefaultScheme = IntegrationTestAuthenticationHandler.SchemeName;
                options.DefaultAuthenticateScheme = IntegrationTestAuthenticationHandler.SchemeName;
                options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
                options.DefaultForbidScheme = IdentityConstants.ApplicationScheme;
            });
        });
    }

    public async Task EnsureSeededAsync()
    {
        if (_isSeeded)
        {
            return;
        }

        var originalConnectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable);
        var originalBlobConnectionString = Environment.GetEnvironmentVariable(BlobConnectionStringVariable);
        IServiceProvider services;
        try
        {
            Environment.SetEnvironmentVariable(ConnectionStringVariable, TestConnectionString);
            Environment.SetEnvironmentVariable(BlobConnectionStringVariable, "UseDevelopmentStorage=true");
            services = Services;
        }
        finally
        {
            Environment.SetEnvironmentVariable(ConnectionStringVariable, originalConnectionString);
            Environment.SetEnvironmentVariable(BlobConnectionStringVariable, originalBlobConnectionString);
        }

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();

        var adventures = new FilmCategory
        {
            Id = 1,
            Name = "Aventures et épopées"
        };
        var action = new FilmCategory
        {
            Id = 2,
            Name = "Action"
        };
        var series = new FilmCategory
        {
            Id = 3,
            Name = "Séries et spectacles"
        };

        db.Categories.AddRange(adventures, action, series);
        db.Films.AddRange(
            CreateFilms(adventures, firstId: 1, count: 10, "Aventure")
                .Concat(CreateFilms(action, firstId: 11, count: 9, "Action"))
                .Concat(CreateFilms(series, firstId: 20, count: 11, "Série")));
        await db.SaveChangesAsync();

        _isSeeded = true;
    }

    private static IEnumerable<Film> CreateFilms(
        FilmCategory category,
        int firstId,
        int count,
        string titlePrefix) =>
        Enumerable.Range(firstId, count).Select(id => new Film
        {
            Id = id,
            Title = $"{titlePrefix} {id - firstId + 1:00}",
            CategoryId = category.Id,
            Category = category,
            ReleaseYear = 1980 + id,
            Price = 5.00m
        });
}

public sealed class IntegrationTestAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "IntegrationTest";
    public const string AuthenticationHeader = "X-Integration-Test-Auth";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey(AuthenticationHeader))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "integration-test-user"),
            new Claim(ClaimTypes.Name, "integration-test")
        };
        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
