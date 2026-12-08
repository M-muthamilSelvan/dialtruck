using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.Models;

public sealed class ProposalTemplate
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, StringLength(150)]
    public string TemplateName { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; } =
        DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } =
        DateTimeOffset.UtcNow;
}