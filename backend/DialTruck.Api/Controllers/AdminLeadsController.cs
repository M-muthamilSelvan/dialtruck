
using System.ComponentModel.DataAnnotations;
using DialTruck.Api.Data;
using DialTruck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/admin/leads")]
[Authorize(Roles = "Admin")]
public sealed class AdminLeadsController(DialTruckDbContext db)
    : ControllerBase
{
    private static readonly string[] AllowedStatuses =
    [
        "New",
        "Qualified",
        "Contacted",
        "Proposal Sent",
        "Won",
        "Lost",
        "Do Not Contact"
    ];

    private static readonly string[] AllowedPriorities =
    [
        "Low",
        "Medium",
        "High"
    ];

    private static readonly string[] AllowedTypes =
    [
        "Apartment",
        "Construction",
        "Commercial",
        "Property Manager",
        "Other"
    ];

    // GET: api/admin/leads
    // Optional filters: ?search=...&status=...&city=...&leadType=...
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] string? city,
        [FromQuery] string? leadType,
        CancellationToken cancellationToken)
    {
        var query = db.Leads.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();

            query = query.Where(lead =>
                lead.CompanyName.Contains(term) ||
                (lead.ContactPerson != null &&
                 lead.ContactPerson.Contains(term)) ||
                (lead.PhoneNumber != null &&
                 lead.PhoneNumber.Contains(term)) ||
                (lead.Email != null &&
                 lead.Email.Contains(term)) ||
                lead.City.Contains(term) ||
                (lead.Area != null && lead.Area.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var statusValue = status.Trim();
            query = query.Where(lead => lead.Status == statusValue);
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            var cityValue = city.Trim();
            query = query.Where(lead => lead.City == cityValue);
        }

        if (!string.IsNullOrWhiteSpace(leadType))
        {
            var typeValue = leadType.Trim();
            query = query.Where(lead => lead.LeadType == typeValue);
        }

        var leads = await query
            .OrderByDescending(lead => lead.UpdatedAt)
            .ToListAsync(cancellationToken);

        return Ok(leads);
    }

    // GET: api/admin/leads/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var lead = await db.Leads
            .AsNoTracking()
            .FirstOrDefaultAsync(
                item => item.Id == id,
                cancellationToken);

        if (lead is null)
            return NotFound(new { message = "Lead not found." });

        return Ok(lead);
    }

    // POST: api/admin/leads
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SaveLeadRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = ValidateRequest(request);
        if (validationError is not null)
            return BadRequest(new { message = validationError });

        var companyName = request.CompanyName.Trim();
        var phone = NormalizeOptional(request.PhoneNumber);
        var email = NormalizeOptional(request.Email);

        var duplicate = await FindDuplicateAsync(
            companyName,
            phone,
            email,
            null,
            cancellationToken);

        if (duplicate)
        {
            return Conflict(new
            {
                message = "A lead with the same company name and contact details already exists."
            });
        }

        var now = DateTimeOffset.UtcNow;

        var lead = new Lead
        {
            CompanyName = companyName,
            ContactPerson = NormalizeOptional(request.ContactPerson),
            PhoneNumber = phone,
            Email = email,
            LeadType = request.LeadType.Trim(),
            Address = NormalizeOptional(request.Address),
            Area = NormalizeOptional(request.Area),
            City = request.City.Trim(),
            PostalCode = NormalizeOptional(request.PostalCode),
            Source = NormalizeOptional(request.Source) ?? "Manual",
            Status = request.Status.Trim(),
            Priority = request.Priority.Trim(),
            Notes = NormalizeOptional(request.Notes),
            NextFollowUpAt = request.NextFollowUpAt,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Leads.Add(lead);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = lead.Id },
            lead);
    }

    // PUT: api/admin/leads/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] SaveLeadRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = ValidateRequest(request);
        if (validationError is not null)
            return BadRequest(new { message = validationError });

        var lead = await db.Leads.FirstOrDefaultAsync(
            item => item.Id == id,
            cancellationToken);

        if (lead is null)
            return NotFound(new { message = "Lead not found." });

        var companyName = request.CompanyName.Trim();
        var phone = NormalizeOptional(request.PhoneNumber);
        var email = NormalizeOptional(request.Email);

        var duplicate = await FindDuplicateAsync(
            companyName,
            phone,
            email,
            id,
            cancellationToken);

        if (duplicate)
        {
            return Conflict(new
            {
                message = "Another lead with the same company name and contact details already exists."
            });
        }

        lead.CompanyName = companyName;
        lead.ContactPerson = NormalizeOptional(request.ContactPerson);
        lead.PhoneNumber = phone;
        lead.Email = email;
        lead.LeadType = request.LeadType.Trim();
        lead.Address = NormalizeOptional(request.Address);
        lead.Area = NormalizeOptional(request.Area);
        lead.City = request.City.Trim();
        lead.PostalCode = NormalizeOptional(request.PostalCode);
        lead.Source = NormalizeOptional(request.Source) ?? "Manual";
        lead.Status = request.Status.Trim();
        lead.Priority = request.Priority.Trim();
        lead.Notes = NormalizeOptional(request.Notes);
        lead.NextFollowUpAt = request.NextFollowUpAt;
        lead.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return Ok(lead);
    }

    // PATCH: api/admin/leads/{id}/status
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateLeadStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (!AllowedStatuses.Contains(request.Status))
        {
            return BadRequest(new
            {
                message = "Invalid status. Choose a valid lead status."
            });
        }

        var lead = await db.Leads.FirstOrDefaultAsync(
            item => item.Id == id,
            cancellationToken);

        if (lead is null)
            return NotFound(new { message = "Lead not found." });

        lead.Status = request.Status;
        lead.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Lead status updated successfully.",
            lead.Id,
            lead.Status,
            lead.UpdatedAt
        });
    }

    private async Task<bool> FindDuplicateAsync(
        string companyName,
        string? phone,
        string? email,
        Guid? excludeId,
        CancellationToken cancellationToken)
    {
        var query = db.Leads.AsQueryable();

        if (excludeId.HasValue)
            query = query.Where(lead => lead.Id != excludeId.Value);

        return await query.AnyAsync(lead =>
            lead.CompanyName.ToLower() == companyName.ToLower() &&
            (
                (phone != null && lead.PhoneNumber == phone) ||
                (email != null &&
                 lead.Email != null &&
                 lead.Email.ToLower() == email.ToLower()) ||
                (phone == null && email == null)
            ),
            cancellationToken);
    }

    private static string? ValidateRequest(SaveLeadRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CompanyName))
            return "Company name is required.";

        if (string.IsNullOrWhiteSpace(request.City))
            return "City is required.";

        if (string.IsNullOrWhiteSpace(request.LeadType) ||
            !AllowedTypes.Contains(request.LeadType.Trim()))
            return "Choose a valid lead type.";

        if (string.IsNullOrWhiteSpace(request.Status) ||
            !AllowedStatuses.Contains(request.Status.Trim()))
            return "Choose a valid lead status.";

        if (string.IsNullOrWhiteSpace(request.Priority) ||
            !AllowedPriorities.Contains(request.Priority.Trim()))
            return "Choose a valid priority.";

        if (!string.IsNullOrWhiteSpace(request.PhoneNumber) &&
            request.PhoneNumber.Trim().Length > 40)
            return "Phone number cannot exceed 40 characters.";

        if (!string.IsNullOrWhiteSpace(request.Email) &&
            !new EmailAddressAttribute().IsValid(request.Email.Trim()))
            return "Enter a valid email address.";

        return null;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}

public sealed class SaveLeadRequest
{
    [Required, StringLength(180, MinimumLength = 2)]
    public string CompanyName { get; set; } = string.Empty;

    [StringLength(120)]
    public string? ContactPerson { get; set; }

    [StringLength(40)]
    public string? PhoneNumber { get; set; }

    [EmailAddress, StringLength(180)]
    public string? Email { get; set; }

    [Required, StringLength(80)]
    public string LeadType { get; set; } = "Apartment";

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(120)]
    public string? Area { get; set; }

    [Required, StringLength(120)]
    public string City { get; set; } = string.Empty;

    [StringLength(12)]
    public string? PostalCode { get; set; }

    [StringLength(60)]
    public string? Source { get; set; } = "Manual";

    [Required, StringLength(40)]
    public string Status { get; set; } = "New";

    [Required, StringLength(30)]
    public string Priority { get; set; } = "Medium";

    [StringLength(2000)]
    public string? Notes { get; set; }
    
    public DateTimeOffset? NextFollowUpAt { get; set; }
}

public sealed class UpdateLeadStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
