# Collection VHS

ASP.NET Core 10 web application with ASP.NET Core Identity accounts stored in
MySQL and private image storage in Azure Blob Storage.

## Pages and API

- `/` — home page with **Sign up** and **Sign in** links
- `/Account/Register` — collects name, email, password, and password confirmation
- `/Account/Login` — signs in with email and password
- `/Account/Logout` — signs out using a POST form
- `GET /api/antiforgery/token` — returns an anti-CSRF token for a signed-in user
- `POST /api/images` — uploads one JPEG, PNG, GIF, or WebP image (10 MiB max)

The image endpoint requires the Identity authentication cookie and the CSRF
token in the `X-CSRF-TOKEN` header. First sign in, then call
`GET /api/antiforgery/token` with the same cookie jar and send its `token` value
as that header on the image upload. Requests without a signed-in user receive
`401 Unauthorized`. ASP.NET Identity stores password hashes, not plaintext
passwords. The MySQL `Users` table stores the name, email, and Identity
password hash. Password confirmation is checked by JavaScript and again on the
server, and is never stored. Passwords must be at least 12 characters with
uppercase, lowercase, numeric, and special characters. Accounts are signed in
immediately after registration; email confirmation has not been configured.

## Project layout

```text
src/CollectionVhs.Api/
  Controllers/       Image upload API
  Data/              MySQL Identity DbContext and migrations
  Identity/          Application user
  Images/            Azure Blob storage abstraction and policy
  Pages/              Home, registration, login, and logout Razor Pages
  wwwroot/css/        Site styling
```

## Configure MySQL

Create a MySQL database and set its connection string in the environment. Do
not commit credentials or put them in `appsettings.json`.

For example, create the empty database in MySQL:

```sql
CREATE DATABASE collection_vhs CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

Then configure the app's connection string:

```shell
export ConnectionStrings__DefaultConnection='Server=localhost;Port=3306;Database=collection_vhs;User=app_user;Password=<your-password>;'
```

Apply the committed Identity schema migration:

```shell
dotnet tool restore
dotnet tool run dotnet-ef database update \
  --project src/CollectionVhs.Api \
  --startup-project src/CollectionVhs.Api
```

The migrations create the ASP.NET Identity schema, with the user table named
`Users`. The second migration renames an existing `AspNetUsers` table and adds
the name column while retaining existing account data. The same connection
string environment variable is used by the migration tool and the application.

## Configure Azure Blob Storage

For Azure, set `AzureBlobStorage__ServiceUri` to the Blob service endpoint,
such as `https://<storage-account>.blob.core.windows.net`. The app uses
`DefaultAzureCredential`: sign in locally with `az login`, or use a managed
identity in Azure. Give that identity the **Storage Blob Data Contributor**
role. The `images` container is created on first upload and stays private.

For local Azurite, use `AzureBlobStorage__ConnectionString=UseDevelopmentStorage=true`
and start Azurite first. You can override the container with
`AzureBlobStorage__ContainerName`.

## Run locally

Configure the MySQL and Blob Storage variables, then start the app:

```shell
export AzureBlobStorage__ServiceUri="https://<storage-account>.blob.core.windows.net"
az login
ASPNETCORE_URLS=http://localhost:5000 dotnet run --no-launch-profile \
  --project src/CollectionVhs.Api
```

Open `http://localhost:5000` and create an account. For production, serve the
site over HTTPS and configure email confirmation and account recovery before
public launch.

For an image archive, extract it outside the repository, for example to
`/Users/laurent/Projects/dotNet/collection-vhs-import/`. This keeps media out
of Git; bulk archive import is not implemented yet.
