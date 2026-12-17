# Cambridge.Api • Task 6

Standalone controller-based ASP.NET Core Web API. This project covers the database foundation and diagnostics. Task 5 Angular remains independent. No CRUD, login, live certificate processing or frontend connection is included.

## 1. Prerequisites

Install the .NET 8 SDK, PostgreSQL 16 or 18 with SQL Shell (psql), and VS Code with the C# extension or Visual Studio. Use a running local PostgreSQL instance on port 5432. Verify with `dotnet --list-sdks` and `SELECT version();` in SQL Shell. On Windows, `Get-Service *postgres*` shows the local service if installed as a Windows service.

## 2. One-time database setup

In SQL Shell, connect as your local PostgreSQL administrator to the postgres database. Run these commands individually, outside a transaction. Skip creation if the dedicated role and database already exist. Do not drop existing databases.

```sql
CREATE ROLE cambridge_user LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE;
\password cambridge_user
CREATE DATABASE cambridge_db OWNER cambridge_user;
```

The psql password prompt asks for a new local password twice. Reconnect as cambridge_user to cambridge_db on localhost. Verify the database, owner and non-superuser status.

```sql
SELECT current_database(), current_user, rolsuper, pg_get_userbyid(datdba) AS owner
FROM pg_roles, pg_database WHERE rolname=current_user AND datname=current_database();
```

## 3. Configure the local secret

Open a terminal in the folder containing Cambridge.Api.csproj. UserSecretsId is already initialized. In PowerShell run the following to enter the password without putting it in shell history. Use your own local database password. Do not commit the connection string.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$credential = Get-Credential -UserName cambridge_user -Message 'Local PostgreSQL password'
$password = $credential.GetNetworkCredential().Password.Replace('"','""')
$connection = 'Host=localhost;Port=5432;Database=cambridge_db;Username=cambridge_user;Password="' + $password + '"'
@{ 'ConnectionStrings:DefaultConnection' = $connection } | ConvertTo-Json -Compress | dotnet user-secrets set
Remove-Variable credential,password,connection
```

On macOS or Linux use `export ASPNETCORE_ENVIRONMENT=Development` and configure the same key with the local .NET user-secrets CLI. The project contains no working credentials. Outside Development, supply ConnectionStrings__DefaultConnection through your environment.

## 4. Apply the included migration and run

```sh
dotnet tool restore
dotnet restore
dotnet build
dotnet ef database update
dotnet run
```

Open [Swagger UI](http://localhost:5080/swagger). Leave the terminal running. InitialCreate and the local dotnet-ef 8.0.11 manifest are included. Do not create a second initial migration. If the database was unavailable during startup, apply the migration and restart the API to seed an empty database.

| GET | Expected response |
| --- | --- |
| /api/health | 200 even during a database outage |
| /api/health/database | 200 when reachable, 503 when unavailable |
| /api/development/database-summary | 200 with eight counts in Development |
| /api/development/training-centers | 200 with six centers and three counts per center in Development |

## 5. Verify

Expand each GET in Swagger, click **Try it out**, then **Execute**. Compare with [recorded results](Verification/swagger-results.json). For the SQL checks, run `psql -h localhost -U cambridge_user -d cambridge_db -v ON_ERROR_STOP=1 -f Verification/verify.sql` from the project folder. The SQL checks roll back all changes.

Use Ctrl+C, run dotnet run again and verify the same counts. To test an outage on an isolated local development instance, leave the API running. Stop only that PostgreSQL instance using Windows Services. Check database health for 503 and API health for 200. Restart PostgreSQL and retry database health for 200. Never perform this test against shared infrastructure.

## Structure and data

- Controllers depend on IDiagnosticsService. Response DTOs contain only status messages, counts and center summaries.
- Data/ApplicationDbContext.cs defines the nine required foreign keys with restricted deletion. Dates are DateOnly. UTC timestamps map to PostgreSQL timestamp with time zone. Enum strings have database check constraints. A unique index prevents a duplicate student in one request.
- DevelopmentSeeder runs only on an empty, migrated development database. A transaction and transaction-scoped advisory lock serialize initial inserts. Existing or partially populated data is left untouched.
- The sample uses a subset of Task 5 fictional centers and trainers. Two students are mapped to included centers and course dates precede the example histories. Three requests each include two students. The six examples cover all stages with 5, 4, 3, 2, 1 and 0 changes. The single points record has ID 1 and weights 10 and 1.
- Swagger and development routes are excluded outside Development. See [verification report](Verification/RESULTS.md) and [Arabic setup notes](START-AR.md).
