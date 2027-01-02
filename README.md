# ECommerceAPI

An e-commerce backend built with ASP.NET Core (.NET 10), EF Core and SQL Server.

> This project is being reworked step by step and is not production-ready.
>
> **Do not deploy it yet.** Any logged-in customer can still read every order and add products to other
> customers' orders. Fixing order ownership is a separate change that must be finished first.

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

2. Point the API at its own database, `ECommerceApiDb`. Do this even if you already have a connection
   string in User Secrets, because that one overrides `appsettings.Development.json` and may still name
   another database, such as `ECommerceDB2`. Stop the API first if it is running.

   ```
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=ECommerceApiDb;Trusted_Connection=True;TrustServerCertificate=True"
   ```

   This replaces only the connection string and keeps `Jwt:Key`. If your SQL Server is not the default
   local instance, change `Server=.` here and in step 4.

3. Check which database the EF Core tools and the API will use. This command changes nothing:

   ```
   dotnet ef dbcontext info
   ```

   It must show:

   ```
   Database name: ECommerceApiDb
   ```

   > **Stop if it shows `ECommerceDB2` or any other name.** Do not run `dotnet ef database update` or
   > start the API. An environment variable overrides User Secrets, so look for one in PowerShell with
   > `Test-Path Env:ConnectionStrings__DefaultConnection`. If it prints `True`, remove the variable
   > where it was set, open a new terminal, and repeat this step.

4. Only after step 3 shows `ECommerceApiDb`, create the database. The command names the target itself,
   so a wrong setting cannot redirect it:

   ```
   dotnet ef database update --connection "Server=.;Database=ECommerceApiDb;Trusted_Connection=True;TrustServerCertificate=True"
   ```

   Do not use `dotnet ef database update` without `--connection`, or `Update-Database` in Visual Studio
   without `-Connection`. Both use whatever database the settings name.

5. Start the API with `dotnet run`, then open `https://localhost:7062/swagger`.
   Swagger is only available in the Development environment.

Registration always creates customers. To make your own account an admin, register it, run this command,
check that it reports 1 row, then log in again:

```powershell
sqlcmd -S . -E -C -d ECommerceApiDb -Q "UPDATE Users SET Role = 0 WHERE Email = N'<your email>'"
```

## Configuration

| Setting | Development | Any other environment |
| --- | --- | --- |
| `Jwt:Key` | User Secrets | Environment variable `Jwt__Key`, or a secret provider |
| `ConnectionStrings:DefaultConnection` | User Secrets, otherwise `appsettings.Development.json`, which holds no password | Environment variable `ConnectionStrings__DefaultConnection`, or a secret provider |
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
