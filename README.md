# Collection VHS

ASP.NET Core Web API for the Collection VHS application. Image files are
stored in a private Azure Blob Storage container. The upload API returns the
generated blob identifier and content type; a metadata database is not part of
this starter structure yet.

```text
src/
  CollectionVhs.Api/
    Controllers/   HTTP endpoints
    Images/        image upload policy and storage abstraction
    Program.cs     dependency injection and Azure configuration
```

## Requirements

- .NET 10 SDK
- An Azure Storage account, or Azurite for local development

## Configure Azure Blob Storage

For Azure, set `AzureBlobStorage__ServiceUri` to the Blob service endpoint,
for example `https://<storage-account>.blob.core.windows.net`.

The application uses `DefaultAzureCredential`: sign in locally with Azure CLI
(`az login`) or use a managed identity when deployed to Azure. Grant that
identity the **Storage Blob Data Contributor** role on the storage account.
The `images` container is created on first upload and remains private.

For local Azurite, set `AzureBlobStorage__ConnectionString` to
`UseDevelopmentStorage=true` and start Azurite first. You can override the
container using `AzureBlobStorage__ContainerName`.

## Run

```shell
dotnet restore
az login
export AzureBlobStorage__ServiceUri="https://<storage-account>.blob.core.windows.net"
ASPNETCORE_URLS=http://localhost:5000 dotnet run --no-launch-profile --project src/CollectionVhs.Api
```

## Upload an image

```shell
curl -i -X POST http://localhost:5000/api/images \
  -F "file=@./example.jpg"
```

The upload endpoint accepts JPEG, PNG, GIF, and WebP files up to 10 MiB.
Successful responses contain the generated blob name and content type, not a
public URL. Blob access is private. The endpoint currently accepts one image
per request; do not expose it publicly until application authentication and
authorization are added.

For an image archive, extract it outside the repository, for example into
`/Users/laurent/Projects/dotNet/collection-vhs-import/`. This keeps large media
files out of Git. Upload individual files through the API; bulk archive import
is not implemented yet.
