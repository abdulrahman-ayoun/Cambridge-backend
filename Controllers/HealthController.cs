using Cambridge.Api.DTOs;
using Cambridge.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cambridge.Api.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController(IDiagnosticsService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<HealthDto> Health() => Ok(service.GetHealth());

    [HttpGet("database")]
    [ProducesResponseType<HealthDto>(200)]
    [ProducesResponseType<HealthDto>(503)]
    public async Task<ActionResult<HealthDto>> Database(CancellationToken token)
    {
        if (await service.CanConnectAsync(token))
            return Ok(new HealthDto("PostgreSQL connected."));
        return StatusCode(503, new HealthDto("PostgreSQL unavailable."));
    }
}
