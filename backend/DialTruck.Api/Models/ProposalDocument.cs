using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.Models;

public sealed class ProposalDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ProposalId { get; set; }

    public int Version { get; set; }

    [Required, StringLength(180)]
    public string FileName { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string StoragePath { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string ContentType { get; set; } = "application/pdf";

    public long FileSize { get; set; }

    [StringLength(100)]
    public string? GeneratedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; } =
        DateTimeOffset.UtcNow;

    public Proposal? Proposal { get; set; }
}