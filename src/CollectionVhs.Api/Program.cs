using Azure.Identity;
using Azure.Storage.Blobs;
using CollectionVhs.Api.Data;
using CollectionVhs.Api.Identity;
using CollectionVhs.Api.Images;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRazorPages();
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

var blobConnectionString = builder.Configuration["AzureBlobStorage:ConnectionString"];
var blobServiceUri = builder.Configuration["AzureBlobStorage:ServiceUri"];

if (!string.IsNullOrWhiteSpace(blobConnectionString))
{
    builder.Services.AddSingleton(new BlobServiceClient(blobConnectionString));
}
else if (Uri.TryCreate(blobServiceUri, UriKind.Absolute, out var serviceUri)
         && serviceUri.Scheme == Uri.UriSchemeHttps)
{
    builder.Services.AddSingleton(new BlobServiceClient(serviceUri, new DefaultAzureCredential()));
}
else
{
    throw new InvalidOperationException(
        "Configure AzureBlobStorage:ConnectionString for local development or " +
        "AzureBlobStorage:ServiceUri for Azure Blob Storage.");
}

builder.Services.AddSingleton<IImageStorage>(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var containerName = configuration["AzureBlobStorage:ContainerName"] ?? "images";
    return new AzureBlobImageStorage(
        serviceProvider.GetRequiredService<BlobServiceClient>(),
        containerName);
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapRazorPages();

app.Run();

public partial class Program { }
