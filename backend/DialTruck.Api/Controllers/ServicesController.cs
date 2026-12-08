using DialTruck.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/services")]
public sealed class ServicesController(DialTruckDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetActive(CancellationToken cancellationToken)
    {
        var services = await db.ServiceCategories.AsNoTracking()
            .Where(service => service.IsActive)
            .OrderBy(service => service.Name)
            .Select(service => new { service.Id, service.Name, service.Slug, service.Description })
            .ToListAsync(cancellationToken);
        return Ok(services);
    }
}
