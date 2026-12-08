using Microsoft.AspNetCore.Mvc;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok", application = "DialTruck.Api", timestampUtc = DateTimeOffset.UtcNow });
}
