# Task 6 · Verification

Tested in an isolated Linux workspace using SDK 8.0.408, PostgreSQL server 16.16, psql 17.12, EF Core and dotnet-ef 8.0.11, Npgsql EF provider 8.0.11 and Swashbuckle 6.6.2.

| Check | Observation |
| --- | --- |
| Build | Debug and Release succeeded with zero warnings and errors |
| Database | cambridge_db owned by cambridge_user, rolsuper false |
| Migration | InitialCreate applied, eight business tables plus __EFMigrationsHistory, no pending model changes |
| Integrity | Invalid hours, date order, negative weight, singleton ID, invalid enum values, duplicate request/student and restricted deletion rejected |
| Swagger UI | All four GET operations executed in Chromium and returned HTTP 200 |
| Summary | 6 centers, 7 trainers, 10 students, 7 courses, 3 requests, 6 certificates, 15 status history entries, 1 points configuration |
| Center aggregates | Six centers totaling 7 trainers, 10 students and 7 courses |
| Seed repeatability | Identical counts after stopping and restarting dotnet run |
| Outage | Stopped the isolated PostgreSQL server. Database health returned 503 and API health stayed at 200 |
| Recovery | Restarted PostgreSQL with the same API process. Database health returned 200 and counts matched |
| Production | Both development URLs and Swagger returned 404. Database health remained 200 |

[Swagger response bodies](swagger-results.json) · [Test output](test-output.txt) · [Repeatable SQL checks](verify.sql)

![Swagger summary operation](swagger-summary.png)

## Part 9 submission text

The standalone Cambridge.Api project built successfully on .NET 8. The InitialCreate migration was applied to PostgreSQL 16. All four GET endpoints returned HTTP 200 in Swagger and the counts matched the required dataset. Restarting the API did not duplicate records. Stopping PostgreSQL changed database health to HTTP 503 while API health remained HTTP 200. After PostgreSQL restarted, database health recovered to HTTP 200 without restarting the API.
