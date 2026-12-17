using Cambridge.Api.Data;
using Cambridge.Api.DTOs;
using Cambridge.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cambridge.Api.Services;

public sealed class DiagnosticsService(ApplicationDbContext db) : IDiagnosticsService
{
    public HealthDto GetHealth() => new("API is running.");

    public async Task<bool> CanConnectAsync(CancellationToken token)
    {
        // A real round trip also detects broken pooled connections.
        try
        {
            await db.Database.ExecuteSqlRawAsync("SELECT 1", token);
            return true;
        }
        catch (Exception) when (!token.IsCancellationRequested)
        {
            return false;
        }
    }

    public async Task<DatabaseSummaryDto> GetSummaryAsync(CancellationToken token) => new(
        await db.TrainingCenters.CountAsync(token),
        await db.Trainers.CountAsync(token),
        await db.Students.CountAsync(token),
        await db.Courses.CountAsync(token),
        await db.CertificateRequests.CountAsync(token),
        await db.Certificates.CountAsync(token),
        await db.CertificateStatusHistories.CountAsync(token),
        await db.PointsConfigurations.CountAsync(token));

    public Task<List<CenterSummaryDto>> GetCentersAsync(CancellationToken token) =>
        db.TrainingCenters.AsNoTracking().OrderBy(c => c.Id)
            .Select(c => new CenterSummaryDto(c.Id, c.Name, c.Trainers.Count, c.Students.Count, c.Courses.Count))
            .ToListAsync(token);
}
