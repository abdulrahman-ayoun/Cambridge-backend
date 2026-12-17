using Cambridge.Api.DTOs;

namespace Cambridge.Api.Interfaces;

public interface IDiagnosticsService
{
    HealthDto GetHealth();
    Task<bool> CanConnectAsync(CancellationToken token);
    Task<DatabaseSummaryDto> GetSummaryAsync(CancellationToken token);
    Task<List<CenterSummaryDto>> GetCentersAsync(CancellationToken token);
}
