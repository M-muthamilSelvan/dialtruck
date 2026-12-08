using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.Models;

public sealed class ProposalApproval
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ProposalId { get; set; }

    [Required, StringLength(30)]
    public string ApprovalStatus { get; set; } = "Pending";

    [StringLength(100)]
    public string? RequestedBy { get; set; }

    [StringLength(100)]
    public string? ApprovedBy { get; set; }

    [StringLength(1000)]
    public string? Comments { get; set; }

    public DateTimeOffset RequestedAt { get; set; } =
        DateTimeOffset.UtcNow;

    public DateTimeOffset? DecidedAt { get; set; }

    public Proposal? Proposal { get; set; }
}