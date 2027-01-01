# ECommerceAPI

An e-commerce backend built with ASP.NET Core (.NET 10), EF Core and SQL Server.

> This project is being reworked step by step and is not production-ready. The only committed
> migration does not yet create the full schema, so product and order endpoints fail on a new database.

## Run it locally

You need the .NET 10 SDK and a local SQL Server. Run these from the repository root.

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

3. Start the API with `dotnet run`, then open `https://localhost:7062/swagger`.
   Swagger is only available in the Development environment.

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
