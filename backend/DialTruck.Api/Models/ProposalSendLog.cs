using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.Models;

public sealed class ProposalSendLog
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ProposalId { get; set; }

    [Required, StringLength(180)]
    public string Recipient { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Channel { get; set; } = "Email";

    [StringLength(180)]
    public string? ProviderMessageId { get; set; }

    [Required, StringLength(30)]
    public string SendStatus { get; set; } = "Pending";

    [StringLength(1000)]
    public string? ErrorMessage { get; set; }

    public DateTimeOffset CreatedAt { get; set; } =
        DateTimeOffset.UtcNow;

    public DateTimeOffset? SentAt { get; set; }

    public Proposal? Proposal { get; set; }
}