# ECommerceAPI

An e-commerce backend built with ASP.NET Core (.NET 10), EF Core and SQL Server.

> This project is being reworked step by step and is not production-ready.

## Run it locally

You need the .NET 10 SDK, a local SQL Server and the EF Core tool
(`dotnet tool install --global dotnet-ef --version 10.0.16`). Run these from the repository root.

1. Create your own JWT signing key. It is stored in your user profile, outside the repository.

   PowerShell:

   ```powershell
   $bytes = New-Object byte[] 64
   [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
   dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($bytes))
   ```

   Bash:

   ```bash
   dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 64 | tr -d '\n')"
   ```

2. If your SQL Server is not the default local instance, override the connection string:

   ```
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>"
   ```

3. Check which database the tools would use, then create it. The name should be `ECommerceApiDb`,
   unless you chose another one in step 2.

   ```
   dotnet ef dbcontext info
   dotnet ef database update
   ```

4. Start the API with `dotnet run`, then open `https://localhost:7062/swagger`.
   Swagger is only available in the Development environment.

Registration always creates customers. To make your own account an admin, register it, run this on the
API's database, then log in again:

```sql
UPDATE Users SET Role = 0 WHERE Email = N'<your email>';
```

## Configuration

| Setting | Development | Any other environment |
| --- | --- | --- |
| `Jwt:Key` | User Secrets | Environment variable `Jwt__Key`, or a secret provider |
| `ConnectionStrings:DefaultConnection` | `appsettings.Development.json`, which holds no password | Environment variable `ConnectionStrings__DefaultConnection`, or a secret provider |
| `Jwt:Issuer`, `Jwt:Audience` | `appsettings.json` | `appsettings.json` |

The app stops at startup when one of these is missing, or when the key is shorter than 32 bytes.
[Why it works this way](docs/decisions/001-jwt-key-and-secrets.md).

## Tests

```
dotnet test tests/ECommerceAPI.Tests
```

Tests that need a database are skipped unless you name a SQL Server for them. Each run creates a
database called `ECommerceApi_Test_<random>` and removes only that one.

```powershell
$env:ECOMMERCE_TEST_SQLSERVER = "Server=.;Trusted_Connection=True;TrustServerCertificate=True"
dotnet test tests/ECommerceAPI.Tests
```
