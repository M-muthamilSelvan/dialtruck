
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using DialTruck.Api.Data;
using DialTruck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/admin/services")]
[Authorize(Roles = "Admin")]
public sealed class AdminServicesController(
    DialTruckDbContext db) : ControllerBase
{
    // GET: api/admin/services
    // Returns active and inactive services for administration.
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var services = await db.ServiceCategories
            .AsNoTracking()
            .OrderBy(service => service.Name)
            .Select(service => new
            {
                service.Id,
                service.Name,
                service.Slug,
                service.Description,
                service.IsActive,
                service.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(services);
    }

    // POST: api/admin/services
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SaveServiceRequest request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        var description = request.Description.Trim();
        var slug = CreateSlug(name);

        if (string.IsNullOrWhiteSpace(slug))
        {
            return BadRequest(new
            {
                message = "Enter a service name containing letters or numbers."
            });
        }

        var duplicate = await db.ServiceCategories
            .AnyAsync(
                service => service.Slug == slug,
                cancellationToken);

        if (duplicate)
        {
            return Conflict(new
            {
                message = "A service with this name already exists."
            });
        }

        var service = new ServiceCategory
        {
            Name = name,
            Slug = slug,
            Description = description,
            IsActive = request.IsActive
        };

        db.ServiceCategories.Add(service);
        await db.SaveChangesAsync(cancellationToken);

        return Created(
            $"/api/admin/services/{service.Id}",
            new
            {
                service.Id,
                service.Name,
                service.Slug,
                service.Description,
                service.IsActive,
                service.CreatedAt
            });
    }

    // PUT: api/admin/services/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] SaveServiceRequest request,
        CancellationToken cancellationToken)
    {
        var service = await db.ServiceCategories
            .FirstOrDefaultAsync(
                item => item.Id == id,
                cancellationToken);

        if (service is null)
        {
            return NotFound(new
            {
                message = "Service not found."
            });
        }

        var name = request.Name.Trim();
        var description = request.Description.Trim();
        var slug = CreateSlug(name);

        if (string.IsNullOrWhiteSpace(slug))
        {
            return BadRequest(new
            {
                message = "Enter a valid service name."
            });
        }

        var duplicate = await db.ServiceCategories
            .AnyAsync(
                item => item.Id != id && item.Slug == slug,
                cancellationToken);

        if (duplicate)
        {
            return Conflict(new
            {
                message = "Another service already uses this name."
            });
        }

        service.Name = name;
        service.Slug = slug;
        service.Description = description;
        service.IsActive = request.IsActive;

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            service.Id,
            service.Name,
            service.Slug,
            service.Description,
            service.IsActive,
            service.CreatedAt
        });
    }

    // PATCH: api/admin/services/{id}/status
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateServiceStatusRequest request,
        CancellationToken cancellationToken)
    {
        var service = await db.ServiceCategories
            .FirstOrDefaultAsync(
                item => item.Id == id,
                cancellationToken);

        if (service is null)
        {
            return NotFound(new
            {
                message = "Service not found."
            });
        }

        service.IsActive = request.IsActive;

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = request.IsActive
                ? "Service activated successfully."
                : "Service deactivated successfully.",
            service.Id,
            service.IsActive
        });
    }

    private static string CreateSlug(string value)
    {
        var slug = value.Trim().ToLowerInvariant();
        slug = Regex.Replace(slug, @"[^a-z0-9]+", "-");
        return slug.Trim('-');
    }
}

public sealed class SaveServiceRequest
{
    [Required]
    [StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(600, MinimumLength = 3)]
    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public sealed class UpdateServiceStatusRequest
{
    public bool IsActive { get; set; }
}
