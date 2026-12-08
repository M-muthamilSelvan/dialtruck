using DialTruck.Api.Data;
using DialTruck.Api.DTOs;
using DialTruck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/admin/proposal-templates")]
[Authorize(Roles = "Admin")]
public sealed class AdminProposalTemplatesController(
    DialTruckDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var templates = await db.ProposalTemplates
            .AsNoTracking()
            .OrderBy(x => x.TemplateName)
            .ToListAsync(cancellationToken);

        return Ok(templates);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SaveProposalTemplateRequest request,
        CancellationToken cancellationToken)
    {
        var template = new ProposalTemplate
        {
            TemplateName = request.TemplateName.Trim(),
            Subject = request.Subject.Trim(),
            Content = request.Content.Trim(),
            IsActive = request.IsActive
        };

        db.ProposalTemplates.Add(template);
        await db.SaveChangesAsync(cancellationToken);

        return Ok(template);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] SaveProposalTemplateRequest request,
        CancellationToken cancellationToken)
    {
        var template = await db.ProposalTemplates.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

        if (template is null)
            return NotFound(new { message = "Template not found." });

        template.TemplateName = request.TemplateName.Trim();
        template.Subject = request.Subject.Trim();
        template.Content = request.Content.Trim();
        template.IsActive = request.IsActive;
        template.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return Ok(template);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var template = await db.ProposalTemplates.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

        if (template is null)
            return NotFound(new { message = "Template not found." });

        db.ProposalTemplates.Remove(template);
        await db.SaveChangesAsync(cancellationToken);

        return Ok(new { message = "Template deleted successfully." });
    }
}