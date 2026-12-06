using CollectionVhs.Api.Data;
using CollectionVhs.Api.Catalog;
using CollectionVhs.Api.Identity;
using CollectionVhs.Api.Images;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddSingleton(CatalogData.Load());
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});

var mysqlConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(mysqlConnectionString))
{
    throw new InvalidOperationException(
        "Configure ConnectionStrings:DefaultConnection with the MySQL connection string.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(mysqlConnectionString));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});

builder.Services.AddAuthorization();

var imageDirectory = builder.Configuration["ImageStorage:Directory"];
if (string.IsNullOrWhiteSpace(imageDirectory) || !Path.IsPathFullyQualified(imageDirectory))
{
    throw new InvalidOperationException(
        "Configure ImageStorage:Directory with an absolute path for image storage.");
}

builder.Services.AddSingleton<IImageStorage>(new LocalImageStorage(imageDirectory));

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/health");
app.MapControllers();
app.MapRazorPages();

app.Run();

public partial class Program { }
