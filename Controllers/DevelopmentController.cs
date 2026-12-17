using Cambridge.Api.DTOs;
using Cambridge.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cambridge.Api.Controllers;

[ApiController]
[Route("api/development")]
public sealed class DevelopmentController(IDiagnosticsService service) : ControllerBase
{
    [HttpGet("database-summary")]
    public async Task<ActionResult<DatabaseSummaryDto>> Summary(CancellationToken token) =>
        Ok(await service.GetSummaryAsync(token));

    [HttpGet("training-centers")]
    public async Task<ActionResult<List<CenterSummaryDto>>> Centers(CancellationToken token) =>
        Ok(await service.GetCentersAsync(token));
}
