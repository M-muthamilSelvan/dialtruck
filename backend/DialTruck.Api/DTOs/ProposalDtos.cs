using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.DTOs;

public sealed class SaveProposalRequest
{
    [Required]
    public Guid LeadId { get; set; }

    public Guid? ProjectId { get; set; }

    [Required, StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(20000)]
    public string Content { get; set; } = string.Empty;

    [Range(0, 999999999)]
    public decimal Amount { get; set; }

    public DateTimeOffset? ValidUntil { get; set; }

    [StringLength(180)]
    public string? RecipientName { get; set; }

    [EmailAddress, StringLength(180)]
    public string? RecipientEmail { get; set; }
}

public sealed class ProposalResponse
{
    public Guid Id { get; set; }
    public Guid LeadId { get; set; }
    public Guid? ProjectId { get; set; }
    public string ProposalNumber { get; set; } = string.Empty;
    public string LeadName { get; set; } = string.Empty;
    public string? ProjectName { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTimeOffset? ValidUntil { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? RecipientName { get; set; }
    public string? RecipientEmail { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public sealed class SaveProposalTemplateRequest
{
    [Required, StringLength(150)]
    public string TemplateName { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(20000)]
    public string Content { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}