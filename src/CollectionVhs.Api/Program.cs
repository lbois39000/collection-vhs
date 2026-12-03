using Azure.Identity;
using Azure.Storage.Blobs;
using CollectionVhs.Api.Images;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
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
app.UseAuthorization();
app.MapControllers();

app.Run();
