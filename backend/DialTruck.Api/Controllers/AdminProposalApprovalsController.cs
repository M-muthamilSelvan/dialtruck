using System.Security.Claims;
using DialTruck.Api.Data;
using DialTruck.Api.DTOs;
using DialTruck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/admin/proposals/{proposalId:guid}")]
[Authorize(Roles = "Admin")]
public sealed class AdminProposalApprovalsController(
    DialTruckDbContext db) : ControllerBase
{
    private string CurrentUser =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? "Admin";

    // Submit a draft for approval
    [HttpPost("request-approval")]
    public async Task<IActionResult> RequestApproval(
        Guid proposalId,
        CancellationToken cancellationToken)
    {
        var proposal = await db.Proposals.FirstOrDefaultAsync(
            x => x.Id == proposalId,
            cancellationToken);

        if (proposal is null)
            return NotFound(new { message = "Proposal not found." });

        if (proposal.Status != "Draft" &&
            proposal.Status != "Rejected")
        {
            return BadRequest(new
            {
                message = "Only Draft or Rejected proposals can be submitted."
            });
        }

        var now = DateTimeOffset.UtcNow;

        var approval = new ProposalApproval
        {
            ProposalId = proposalId,
            ApprovalStatus = "Pending",
            RequestedBy = CurrentUser,
            RequestedAt = now
        };

        proposal.Status = "PendingApproval";
        proposal.UpdatedAt = now;

        db.ProposalApprovals.Add(approval);

        await db.SaveChangesAsync(cancellationToken);

       return Ok(new
{
    message = "Proposal submitted for approval.",
    proposalId = proposal.Id,
    proposalNumber = proposal.ProposalNumber,
    proposalStatus = proposal.Status,
    approvalId = approval.Id
});
    }

    // Approve proposal
    [HttpPatch("approve")]
    public async Task<IActionResult> Approve(
        Guid proposalId,
        [FromBody] ProposalApprovalRequest request,
        CancellationToken cancellationToken)
    {
        var proposal = await db.Proposals.FirstOrDefaultAsync(
            x => x.Id == proposalId,
            cancellationToken);

        if (proposal is null)
            return NotFound(new { message = "Proposal not found." });

        if (proposal.Status != "PendingApproval")
            return BadRequest(new
            {
                message = "Proposal is not awaiting approval."
            });

        var approval = await db.ProposalApprovals
            .Where(x => x.ProposalId == proposalId &&
                        x.ApprovalStatus == "Pending")
            .OrderByDescending(x => x.RequestedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (approval is null)
            return BadRequest(new
            {
                message = "Pending approval record not found."
            });

        var now = DateTimeOffset.UtcNow;

        approval.ApprovalStatus = "Approved";
        approval.ApprovedBy = CurrentUser;
        approval.Comments = request.Comments?.Trim();
        approval.DecidedAt = now;

        proposal.Status = "Approved";
        proposal.ApprovedBy = CurrentUser;
        proposal.ApprovedAt = now;
        proposal.UpdatedAt = now;

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Proposal approved successfully.",
            proposal.Id,
            proposal.Status,
            approval.DecidedAt
        });
    }

    // Reject proposal
    [HttpPatch("reject")]
    public async Task<IActionResult> Reject(
        Guid proposalId,
        [FromBody] ProposalApprovalRequest request,
        CancellationToken cancellationToken)
    {
        var proposal = await db.Proposals.FirstOrDefaultAsync(
            x => x.Id == proposalId,
            cancellationToken);

        if (proposal is null)
            return NotFound(new { message = "Proposal not found." });

        if (proposal.Status != "PendingApproval")
            return BadRequest(new
            {
                message = "Proposal is not awaiting approval."
            });

        var approval = await db.ProposalApprovals
            .Where(x => x.ProposalId == proposalId &&
                        x.ApprovalStatus == "Pending")
            .OrderByDescending(x => x.RequestedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (approval is null)
            return BadRequest(new
            {
                message = "Pending approval record not found."
            });

        var now = DateTimeOffset.UtcNow;

        approval.ApprovalStatus = "Rejected";
        approval.ApprovedBy = CurrentUser;
        approval.Comments = request.Comments?.Trim();
        approval.DecidedAt = now;

        proposal.Status = "Rejected";
        proposal.ApprovedBy = null;
        proposal.ApprovedAt = null;
        proposal.UpdatedAt = now;

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Proposal rejected.",
            proposal.Id,
            proposal.Status,
            approval.Comments
        });
    }

    // Get proposal approval history
    [HttpGet("approvals")]
    public async Task<IActionResult> GetApprovalHistory(
        Guid proposalId,
        CancellationToken cancellationToken)
    {
        var exists = await db.Proposals.AnyAsync(
            x => x.Id == proposalId,
            cancellationToken);

        if (!exists)
            return NotFound(new { message = "Proposal not found." });

        var history = await db.ProposalApprovals
            .AsNoTracking()
            .Where(x => x.ProposalId == proposalId)
            .OrderByDescending(x => x.RequestedAt)
            .Select(x => new
            {
                x.Id,
                x.ApprovalStatus,
                x.RequestedBy,
                x.ApprovedBy,
                x.Comments,
                x.RequestedAt,
                x.DecidedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(history);
    }
}