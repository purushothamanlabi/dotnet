# Database Migration Steps

This project uses Entity Framework Core migrations to create the MySQL tables for the API.

## Database Connection

The app connects to this local MySQL database:

```text
Server=127.0.0.1
Port=3306
Database=mysqltest
User=root
Password=root
SslMode=Disabled
```

The connection string is stored in:

```text
appsettings.json
appsettings.Development.json
```

## One-Time Setup

Restore NuGet packages:

```powershell
dotnet restore .\first-last-dot-net.csproj
```

If the EF CLI tool is not installed for this repo, create the local tool manifest and install it:

```powershell
dotnet new tool-manifest --force
dotnet tool install dotnet-ef --version 10.0.7
```

## Create a Migration

Run this when you change database models, such as adding or editing entities:

```powershell
dotnet tool run dotnet-ef migrations add InitialCreateProducts --project .\first-last-dot-net.csproj --startup-project .\first-last-dot-net.csproj --output-dir Data\Migrations
```

Use a new migration name for later changes, for example:

```powershell
dotnet tool run dotnet-ef migrations add AddProductCategory --project .\first-last-dot-net.csproj --startup-project .\first-last-dot-net.csproj --output-dir Data\Migrations
```

## Apply Migrations To MySQL

Run this to create or update tables in the `mysqltest` database:

```powershell
dotnet tool run dotnet-ef database update --project .\first-last-dot-net.csproj --startup-project .\first-last-dot-net.csproj
```

If the project is already built and you only want to apply migrations:

```powershell
dotnet tool run dotnet-ef database update --no-build --project .\first-last-dot-net.csproj --startup-project .\first-last-dot-net.csproj
```

## Verify Tables

Use MySQL CLI to confirm the tables were created:

```powershell
mysql --host=127.0.0.1 --port=3306 --user=root --password=root mysqltest --execute="SHOW TABLES;"
```

Expected tables:

```text
__efmigrationshistory
products
```

## Run The API

Start the backend:

```powershell
dotnet run --project .\first-last-dot-net.csproj --launch-profile http
```

The Products CRUD endpoints are available at:

```text
GET    /api/products
GET    /api/products/{id}
POST   /api/products
PUT    /api/products/{id}
DELETE /api/products/{id}
```
