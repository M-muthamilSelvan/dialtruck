 
using System.Security.Claims;
using DialTruck.Api.Data;
using DialTruck.Api.DTOs;
using DialTruck.Api.Models;
using DialTruck.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/admin/proposals")]
[Authorize(Roles = "Admin")]
 public sealed class AdminProposalsController(
    DialTruckDbContext db,
    ProposalPdfService pdfService,
    IWebHostEnvironment environment,
    IProposalEmailService emailService) : ControllerBase
{
    // GET: api/admin/proposals
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var query = db.Proposals
            .AsNoTracking()
            .Include(x => x.Lead)
            .Include(x => x.Project)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();

            query = query.Where(x =>
                x.ProposalNumber.Contains(term) ||
                x.Title.Contains(term) ||
                x.Lead!.CompanyName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status.Trim());
        }

        var proposals = await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ProposalResponse
            {
                Id = x.Id,
                LeadId = x.LeadId,
                ProjectId = x.ProjectId,
                ProposalNumber = x.ProposalNumber,
                LeadName = x.Lead!.CompanyName,
                ProjectName = x.Project != null
                    ? x.Project.ProjectName
                    : null,
                Title = x.Title,
                Subject = x.Subject,
                Content = x.Content,
                Amount = x.Amount,
                ValidUntil = x.ValidUntil,
                Status = x.Status,
                RecipientName = x.RecipientName,
                RecipientEmail = x.RecipientEmail,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(proposals);
    }

    // GET: api/admin/proposals/{id}/download
    // Generate, save and download a new PDF version.
    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> DownloadPdf(
        Guid id,
        CancellationToken cancellationToken)
    {
        var proposal = await db.Proposals
            .AsNoTracking()
            .Include(x => x.Lead)
            .Include(x => x.Project)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (proposal is null)
        {
            return NotFound(new
            {
                message = "Proposal not found."
            });
        }

        // Generate PDF using the existing PDF service.
        var pdf = pdfService.Generate(proposal);

        // Generate the next document version.
        var currentVersion = await db.ProposalDocuments
            .Where(x => x.ProposalId == id)
            .Select(x => (int?)x.Version)
            .MaxAsync(cancellationToken);

        var version = (currentVersion ?? 0) + 1;

        var fileName = $"{proposal.ProposalNumber}-v{version}.pdf";

        // Build storage directory.
        var relativeDirectory = Path.Combine(
            "App_Data",
            "ProposalDocuments",
            id.ToString("N"));

        var absoluteDirectory = Path.Combine(
            environment.ContentRootPath,
            relativeDirectory);

        Directory.CreateDirectory(absoluteDirectory);

        var absolutePath = Path.Combine(
            absoluteDirectory,
            fileName);

        var relativePath = Path.Combine(
            relativeDirectory,
            fileName);

        // Save generated PDF to server storage.
        await System.IO.File.WriteAllBytesAsync(
            absolutePath,
            pdf,
            cancellationToken);

        var document = new ProposalDocument
        {
            ProposalId = id,
            Version = version,
            FileName = fileName,
            StoragePath = relativePath,
            ContentType = "application/pdf",
            FileSize = pdf.LongLength,
            GeneratedBy =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub")
                ?? "Admin",
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.ProposalDocuments.Add(document);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            // Avoid leaving an orphaned PDF if database saving fails.
            if (System.IO.File.Exists(absolutePath))
            {
                System.IO.File.Delete(absolutePath);
            }

            throw;
        }

        return File(
            pdf,
            "application/pdf",
            fileName);
    }

    // GET: api/admin/proposals/{id}/documents
    // Get all generated PDF versions for a proposal.
    [HttpGet("{id:guid}/documents")]
    public async Task<IActionResult> GetDocumentHistory(
        Guid id,
        CancellationToken cancellationToken)
    {
        var exists = await db.Proposals.AnyAsync(
            x => x.Id == id,
            cancellationToken);

        if (!exists)
        {
            return NotFound(new
            {
                message = "Proposal not found."
            });
        }

        var documents = await db.ProposalDocuments
            .AsNoTracking()
            .Where(x => x.ProposalId == id)
            .OrderByDescending(x => x.Version)
            .Select(x => new
            {
                x.Id,
                x.ProposalId,
                x.Version,
                x.FileName,
                x.ContentType,
                x.FileSize,
                x.GeneratedBy,
                x.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(documents);
    }

    // GET: api/admin/proposals/{id}/documents/{documentId}/download
    // Download a previously generated PDF version.
    [HttpGet("{id:guid}/documents/{documentId:guid}/download")]
    public async Task<IActionResult> DownloadPreviousDocument(
        Guid id,
        Guid documentId,
        CancellationToken cancellationToken)
    {
        var document = await db.ProposalDocuments
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == documentId &&
                     x.ProposalId == id,
                cancellationToken);

        if (document is null)
        {
            return NotFound(new
            {
                message = "Document not found."
            });
        }

        // Resolve and validate the stored path.
        var root = Path.GetFullPath(environment.ContentRootPath);

        var path = Path.GetFullPath(
            Path.Combine(root, document.StoragePath));

        var relativePath = Path.GetRelativePath(root, path);

        // Prevent access outside the application directory.
        if (Path.IsPathRooted(relativePath) ||
            relativePath == ".." ||
            relativePath.StartsWith(
                ".." + Path.DirectorySeparatorChar,
                StringComparison.Ordinal))
        {
            return BadRequest(new
            {
                message = "Invalid document path."
            });
        }

        if (!System.IO.File.Exists(path))
        {
            return NotFound(new
            {
                message = "PDF file not found on server."
            });
        }

        return PhysicalFile(
            path,
            document.ContentType,
            document.FileName);
    }

    // GET: api/admin/proposals/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var proposal = await db.Proposals
            .AsNoTracking()
            .Include(x => x.Lead)
            .Include(x => x.Project)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (proposal is null)
        {
            return NotFound(new
            {
                message = "Proposal not found."
            });
        }

        return Ok(new ProposalResponse
        {
            Id = proposal.Id,
            LeadId = proposal.LeadId,
            ProjectId = proposal.ProjectId,
            ProposalNumber = proposal.ProposalNumber,
            LeadName = proposal.Lead?.CompanyName ?? "",
            ProjectName = proposal.Project?.ProjectName,
            Title = proposal.Title,
            Subject = proposal.Subject,
            Content = proposal.Content,
            Amount = proposal.Amount,
            ValidUntil = proposal.ValidUntil,
            Status = proposal.Status,
            RecipientName = proposal.RecipientName,
            RecipientEmail = proposal.RecipientEmail,
            CreatedAt = proposal.CreatedAt,
            UpdatedAt = proposal.UpdatedAt
        });
    }

    // POST: api/admin/proposals
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SaveProposalRequest request,
        CancellationToken cancellationToken)
    {
        var lead = await db.Leads
            .FirstOrDefaultAsync(
                x => x.Id == request.LeadId,
                cancellationToken);

        if (lead is null)
        {
            return BadRequest(new
            {
                message = "Selected lead does not exist."
            });
        }

        if (request.ProjectId.HasValue)
        {
            var projectExists = await db.LeadProjects.AnyAsync(
                x => x.Id == request.ProjectId.Value &&
                     x.LeadId == request.LeadId,
                cancellationToken);

            if (!projectExists)
            {
                return BadRequest(new
                {
                    message = "Selected project does not belong to this lead."
                });
            }
        }

        var now = DateTimeOffset.UtcNow;

        var proposal = new Proposal
        {
            LeadId = request.LeadId,
            ProjectId = request.ProjectId,

            ProposalNumber =
                $"DT-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",

            Title = request.Title.Trim(),
            Subject = request.Subject.Trim(),
            Content = request.Content.Trim(),
            Amount = request.Amount,
            ValidUntil = request.ValidUntil,
            RecipientName = request.RecipientName?.Trim(),
            RecipientEmail = request.RecipientEmail?.Trim(),
            Status = "Draft",

            CreatedBy =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub"),

            CreatedAt = now,
            UpdatedAt = now
        };

        db.Proposals.Add(proposal);

        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = proposal.Id },
            new
            {
                proposal.Id,
                proposal.ProposalNumber,
                proposal.Status,
                proposal.CreatedAt
            });
    }

    // PUT: api/admin/proposals/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] SaveProposalRequest request,
        CancellationToken cancellationToken)
    {
        var proposal = await db.Proposals.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

        if (proposal is null)
        {
            return NotFound(new
            {
                message = "Proposal not found."
            });
        }

        if (proposal.Status != "Draft")
        {
            return BadRequest(new
            {
                message = "Only draft proposals can be edited."
            });
        }

        var leadExists = await db.Leads.AnyAsync(
            x => x.Id == request.LeadId,
            cancellationToken);

        if (!leadExists)
        {
            return BadRequest(new
            {
                message = "Selected lead does not exist."
            });
        }

        if (request.ProjectId.HasValue)
        {
            var projectExists = await db.LeadProjects.AnyAsync(
                x => x.Id == request.ProjectId.Value &&
                     x.LeadId == request.LeadId,
                cancellationToken);

            if (!projectExists)
            {
                return BadRequest(new
                {
                    message = "Selected project does not belong to this lead."
                });
            }
        }

        proposal.LeadId = request.LeadId;
        proposal.ProjectId = request.ProjectId;
        proposal.Title = request.Title.Trim();
        proposal.Subject = request.Subject.Trim();
        proposal.Content = request.Content.Trim();
        proposal.Amount = request.Amount;
        proposal.ValidUntil = request.ValidUntil;
        proposal.RecipientName = request.RecipientName?.Trim();
        proposal.RecipientEmail = request.RecipientEmail?.Trim();
        proposal.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Proposal updated successfully.",
            proposal.Id,
            proposal.ProposalNumber
        });
    }

    // DELETE: api/admin/proposals/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var proposal = await db.Proposals.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

        if (proposal is null)
        {
            return NotFound(new
            {
                message = "Proposal not found."
            });
        }

        if (proposal.Status != "Draft")
        {
            return BadRequest(new
            {
                message = "Only draft proposals can be deleted."
            });
        }

        db.Proposals.Remove(proposal);

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Proposal deleted successfully."
        });
    }


    // POST: api/admin/proposals/{id}/send
[HttpPost("{id:guid}/send")]
public async Task<IActionResult> SendProposal(
    Guid id,
    CancellationToken cancellationToken)
{
    var proposal = await db.Proposals
        .Include(x => x.Lead)
        .Include(x => x.Project)
        .FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

    if (proposal is null)
        return NotFound(new
        {
            message = "Proposal not found."
        });

    if (proposal.Status != "Approved" &&
        proposal.Status != "Sent")
    {
        return BadRequest(new
        {
            message = "Only approved proposals can be sent."
        });
    }

    var recipientEmail =
        proposal.RecipientEmail ?? proposal.Lead?.Email;

    if (string.IsNullOrWhiteSpace(recipientEmail))
        return BadRequest(new
        {
            message = "No recipient email is available."
        });

    var recipientName =
        proposal.RecipientName ??
        proposal.Lead?.ContactPerson ??
        "Customer";

    var pdf = pdfService.Generate(proposal);

    var sendLog = new ProposalSendLog
    {
        ProposalId = proposal.Id,
        Recipient = recipientEmail,
        Channel = "Email",
        SendStatus = "Pending",
        CreatedAt = DateTimeOffset.UtcNow
    };

    db.ProposalSendLogs.Add(sendLog);

    try
    {
        var providerMessageId =
            await emailService.SendProposalAsync(
                recipientEmail,
                recipientName,
                proposal.Subject,
                proposal.Content,
                $"{proposal.ProposalNumber}.pdf",
                pdf,
                cancellationToken);

        sendLog.SendStatus = "Sent";
        sendLog.ProviderMessageId = providerMessageId;
        sendLog.SentAt = DateTimeOffset.UtcNow;

        proposal.Status = "Sent";
        proposal.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Proposal accepted by the email provider.",
            proposalId = proposal.Id,
            proposal.Status,
            recipient = recipientEmail,
            sendLogId = sendLog.Id,
            providerMessageId
        });
    }
    catch (Exception)
    {
        sendLog.SendStatus = "Failed";
        sendLog.ErrorMessage =
            "Email provider failed to accept the message.";

        await db.SaveChangesAsync(cancellationToken);

        return StatusCode(502, new
        {
            message = "Email sending failed. Check SMTP configuration and send logs.",
            sendLogId = sendLog.Id
        });
    }
}


// GET: api/admin/proposals/{id}/send-history
[HttpGet("{id:guid}/send-history")]
public async Task<IActionResult> GetSendHistory(
    Guid id,
    CancellationToken cancellationToken)
{
    var exists = await db.Proposals.AnyAsync(
        x => x.Id == id,
        cancellationToken);

    if (!exists)
        return NotFound(new
        {
            message = "Proposal not found."
        });

    var history = await db.ProposalSendLogs
        .AsNoTracking()
        .Where(x => x.ProposalId == id)
        .OrderByDescending(x => x.CreatedAt)
        .Select(x => new
        {
            x.Id,
            x.Recipient,
            x.Channel,
            x.SendStatus,
            x.ProviderMessageId,
            x.ErrorMessage,
            x.CreatedAt,
            x.SentAt
        })
        .ToListAsync(cancellationToken);

    return Ok(history);
}
}
