using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.Models;

public sealed class Proposal
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid LeadId { get; set; }
    public Guid? ProjectId { get; set; }

    [Required, StringLength(50)]
    public string ProposalNumber { get; set; } = string.Empty;

    [Required, StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    [Range(0, 999999999)]
    public decimal Amount { get; set; }

    public DateTimeOffset? ValidUntil { get; set; }

    [Required, StringLength(30)]
    public string Status { get; set; } = "Draft";

    [StringLength(180)]
    public string? RecipientName { get; set; }

    [EmailAddress, StringLength(180)]
    public string? RecipientEmail { get; set; }

    [StringLength(100)]
    public string? CreatedBy { get; set; }

    [StringLength(100)]
    public string? ApprovedBy { get; set; }

    public DateTimeOffset? ApprovedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; } =
        DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } =
        DateTimeOffset.UtcNow;

    public Lead? Lead { get; set; }
    public LeadProject? Project { get; set; }
}