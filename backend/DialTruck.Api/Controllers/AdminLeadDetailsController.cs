using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using DialTruck.Api.Data;
using DialTruck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

// Additive CRM detail APIs. Existing AdminLeadsController endpoints remain unchanged.
[ApiController]
[Route("api/admin/leads/{leadId:guid}")]
[Authorize(Roles = "Admin")]
public sealed class AdminLeadDetailsController(DialTruckDbContext db) : ControllerBase
{
    [HttpGet("contacts")]
    public async Task<IActionResult> GetContacts(Guid leadId, CancellationToken ct)
    {
        if (!await LeadExists(leadId, ct)) return NotFound(new { message = "Lead not found." });
        return Ok(await db.LeadContacts.AsNoTracking().Where(x => x.LeadId == leadId)
            .OrderByDescending(x => x.IsPrimary).ThenBy(x => x.FullName).ToListAsync(ct));
    }

    [HttpPost("contacts")]
    public async Task<IActionResult> CreateContact(Guid leadId, SaveLeadContactRequest request, CancellationToken ct)
    {
        if (!await LeadExists(leadId, ct)) return NotFound(new { message = "Lead not found." });
        var error = ValidateContact(request);
        if (error is not null) return BadRequest(new { message = error });
        if (request.IsPrimary)
        {
            var existing = await db.LeadContacts.Where(x => x.LeadId == leadId && x.IsPrimary).ToListAsync(ct);
            foreach (var item in existing) item.IsPrimary = false;
        }
        var now = DateTimeOffset.UtcNow;
        var itemToAdd = new LeadContact {
            LeadId = leadId, FullName = request.FullName.Trim(), RoleTitle = Clean(request.RoleTitle),
            PhoneNumber = Clean(request.PhoneNumber), Email = Clean(request.Email),
            SourceUrl = Clean(request.SourceUrl), VerificationStatus = request.VerificationStatus,
            IsPrimary = request.IsPrimary, DoNotContact = request.DoNotContact, CreatedAt = now, UpdatedAt = now
        };
        db.LeadContacts.Add(itemToAdd);
        db.LeadActivities.Add(new LeadActivity { LeadId = leadId, ActivityType = "System", Subject = "Contact added",
            Details = $"Added contact: {itemToAdd.FullName}", ActorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") });
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetContacts), new { leadId }, itemToAdd);
    }

    [HttpPut("contacts/{contactId:guid}")]
    public async Task<IActionResult> UpdateContact(Guid leadId, Guid contactId, SaveLeadContactRequest request, CancellationToken ct)
    {
        var item = await db.LeadContacts.FirstOrDefaultAsync(x => x.Id == contactId && x.LeadId == leadId, ct);
        if (item is null) return NotFound(new { message = "Contact not found." });
        var error = ValidateContact(request);
        if (error is not null) return BadRequest(new { message = error });
        if (request.IsPrimary)
        {
            var others = await db.LeadContacts.Where(x => x.LeadId == leadId && x.Id != contactId && x.IsPrimary).ToListAsync(ct);
            foreach (var other in others) other.IsPrimary = false;
        }
        item.FullName = request.FullName.Trim(); item.RoleTitle = Clean(request.RoleTitle);
        item.PhoneNumber = Clean(request.PhoneNumber); item.Email = Clean(request.Email);
        item.SourceUrl = Clean(request.SourceUrl); item.VerificationStatus = request.VerificationStatus;
        item.IsPrimary = request.IsPrimary; item.DoNotContact = request.DoNotContact; item.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return Ok(item);
    }

    [HttpDelete("contacts/{contactId:guid}")]
    public async Task<IActionResult> DeleteContact(Guid leadId, Guid contactId, CancellationToken ct)
    {
        var item = await db.LeadContacts.FirstOrDefaultAsync(x => x.Id == contactId && x.LeadId == leadId, ct);
        if (item is null) return NotFound(new { message = "Contact not found." });
        db.LeadContacts.Remove(item);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("projects")]
    public async Task<IActionResult> GetProjects(Guid leadId, CancellationToken ct)
    {
        if (!await LeadExists(leadId, ct)) return NotFound(new { message = "Lead not found." });
        return Ok(await db.LeadProjects.AsNoTracking().Where(x => x.LeadId == leadId)
            .OrderByDescending(x => x.UpdatedAt).ToListAsync(ct));
    }

    [HttpPost("projects")]
    public async Task<IActionResult> CreateProject(Guid leadId, SaveLeadProjectRequest request, CancellationToken ct)
    {
        if (!await LeadExists(leadId, ct)) return NotFound(new { message = "Lead not found." });
        if (string.IsNullOrWhiteSpace(request.ProjectName) || string.IsNullOrWhiteSpace(request.City))
            return BadRequest(new { message = "Project name and city are required." });
        if (!new[] { "Residential", "Commercial", "Mixed Use", "Other" }.Contains(request.ProjectType))
            return BadRequest(new { message = "Invalid project type." });
        if (!new[] { "Planned", "Under Construction", "Completed", "On Hold", "Unknown" }.Contains(request.ProjectStatus))
            return BadRequest(new { message = "Invalid project status." });
        var now = DateTimeOffset.UtcNow;
        var project = new LeadProject { LeadId = leadId, ProjectName = request.ProjectName.Trim(),
            ProjectType = request.ProjectType, ProjectStatus = request.ProjectStatus, Address = Clean(request.Address),
            Area = Clean(request.Area), City = request.City.Trim(), SourceUrl = Clean(request.SourceUrl),
            Source = Clean(request.Source) ?? "Manual", LastVerifiedAt = request.LastVerifiedAt,
            Notes = Clean(request.Notes), CreatedAt = now, UpdatedAt = now };
        db.LeadProjects.Add(project);
        db.LeadActivities.Add(new LeadActivity { LeadId = leadId, ActivityType = "System", Subject = "Project added",
            Details = $"Added project: {project.ProjectName}", ActorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") });
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetProjects), new { leadId }, project);
    }

    [HttpPut("projects/{projectId:guid}")]
    public async Task<IActionResult> UpdateProject(Guid leadId, Guid projectId, SaveLeadProjectRequest request, CancellationToken ct)
    {
        var project = await db.LeadProjects.FirstOrDefaultAsync(x => x.Id == projectId && x.LeadId == leadId, ct);
        if (project is null) return NotFound(new { message = "Project not found." });
        if (string.IsNullOrWhiteSpace(request.ProjectName) || string.IsNullOrWhiteSpace(request.City))
            return BadRequest(new { message = "Project name and city are required." });
        if (!new[] { "Residential", "Commercial", "Mixed Use", "Other" }.Contains(request.ProjectType) ||
            !new[] { "Planned", "Under Construction", "Completed", "On Hold", "Unknown" }.Contains(request.ProjectStatus))
            return BadRequest(new { message = "Invalid project type or status." });
        project.ProjectName = request.ProjectName.Trim(); project.ProjectType = request.ProjectType;
        project.ProjectStatus = request.ProjectStatus; project.Address = Clean(request.Address);
        project.Area = Clean(request.Area); project.City = request.City.Trim(); project.SourceUrl = Clean(request.SourceUrl);
        project.Source = Clean(request.Source) ?? "Manual"; project.LastVerifiedAt = request.LastVerifiedAt;
        project.Notes = Clean(request.Notes); project.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return Ok(project);
    }

    [HttpDelete("projects/{projectId:guid}")]
    public async Task<IActionResult> DeleteProject(Guid leadId, Guid projectId, CancellationToken ct)
    {
        var project = await db.LeadProjects.FirstOrDefaultAsync(x => x.Id == projectId && x.LeadId == leadId, ct);
        if (project is null) return NotFound(new { message = "Project not found." });
        db.LeadProjects.Remove(project);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("activities")]
    public async Task<IActionResult> GetActivities(Guid leadId, [FromQuery] bool? completed, CancellationToken ct)
    {
        if (!await LeadExists(leadId, ct)) return NotFound(new { message = "Lead not found." });
        var query = db.LeadActivities.AsNoTracking().Where(x => x.LeadId == leadId);
        if (completed.HasValue) query = query.Where(x => x.Completed == completed.Value);
        return Ok(await query.OrderByDescending(x => x.OccurredAt ?? x.CreatedAt).ToListAsync(ct));
    }

    [HttpPost("activities")]
    public async Task<IActionResult> CreateActivity(Guid leadId, SaveLeadActivityRequest request, CancellationToken ct)
    {
        if (!await LeadExists(leadId, ct)) return NotFound(new { message = "Lead not found." });
        if (string.IsNullOrWhiteSpace(request.Subject)) return BadRequest(new { message = "Activity subject is required." });
        if (!new[] { "Call", "Email", "WhatsApp", "Meeting", "Site Visit", "Note", "Proposal", "Follow-up", "System" }.Contains(request.ActivityType))
            return BadRequest(new { message = "Invalid activity type." });
        var activity = new LeadActivity { LeadId = leadId, ActivityType = request.ActivityType,
            Subject = request.Subject.Trim(), Details = Clean(request.Details), ContactName = Clean(request.ContactName),
            ActorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub"),
            OccurredAt = request.OccurredAt ?? DateTimeOffset.UtcNow, NextFollowUpAt = request.NextFollowUpAt,
            Completed = request.Completed, CreatedAt = DateTimeOffset.UtcNow };
        db.LeadActivities.Add(activity);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetActivities), new { leadId }, activity);
    }

    [HttpPatch("activities/{activityId:guid}/complete")]
    public async Task<IActionResult> CompleteActivity(Guid leadId, Guid activityId, CancellationToken ct)
    {
        var activity = await db.LeadActivities.FirstOrDefaultAsync(x => x.Id == activityId && x.LeadId == leadId, ct);
        if (activity is null) return NotFound(new { message = "Activity not found." });
        activity.Completed = true;
        await db.SaveChangesAsync(ct);
        return Ok(activity);
    }

    private Task<bool> LeadExists(Guid id, CancellationToken ct) =>
        db.Leads.AnyAsync(x => x.Id == id, ct);

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? ValidateContact(SaveLeadContactRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName)) return "Contact name is required.";
        if (!new[] { "Unverified", "Verified", "Unavailable" }.Contains(request.VerificationStatus))
            return "Invalid verification status.";
        if (!string.IsNullOrWhiteSpace(request.Email) && !new EmailAddressAttribute().IsValid(request.Email.Trim()))
            return "Enter a valid email address.";
        return null;
    }
}

public sealed class SaveLeadContactRequest
{
    [Required, StringLength(120)] public string FullName { get; set; } = string.Empty;
    [StringLength(120)] public string? RoleTitle { get; set; }
    [StringLength(40)] public string? PhoneNumber { get; set; }
    [EmailAddress, StringLength(180)] public string? Email { get; set; }
    [StringLength(300)] public string? SourceUrl { get; set; }
    [Required] public string VerificationStatus { get; set; } = "Unverified";
    public bool IsPrimary { get; set; }
    public bool DoNotContact { get; set; }
}

public sealed class SaveLeadProjectRequest
{
    [Required, StringLength(180)] public string ProjectName { get; set; } = string.Empty;
    [Required] public string ProjectType { get; set; } = "Residential";
    [Required] public string ProjectStatus { get; set; } = "Unknown";
    [StringLength(250)] public string? Address { get; set; }
    [StringLength(120)] public string? Area { get; set; }
    [Required, StringLength(120)] public string City { get; set; } = string.Empty;
    [StringLength(300)] public string? SourceUrl { get; set; }
    [StringLength(60)] public string? Source { get; set; } = "Manual";
    public DateTimeOffset? LastVerifiedAt { get; set; }
    [StringLength(1500)] public string? Notes { get; set; }
}

public sealed class SaveLeadActivityRequest
{
    [Required] public string ActivityType { get; set; } = "Note";
    [Required, StringLength(180)] public string Subject { get; set; } = string.Empty;
    [StringLength(3000)] public string? Details { get; set; }
    [StringLength(180)] public string? ContactName { get; set; }
    public DateTimeOffset? OccurredAt { get; set; }
    public DateTimeOffset? NextFollowUpAt { get; set; }
    public bool Completed { get; set; }
}