using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.Models;

public sealed class LeadActivity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LeadId { get; set; }
    [Required, StringLength(40)] public string ActivityType { get; set; } = "Note";
    [Required, StringLength(180)] public string Subject { get; set; } = string.Empty;
    [StringLength(3000)] public string? Details { get; set; }
    [StringLength(180)] public string? ContactName { get; set; }
    [StringLength(180)] public string? ActorUserId { get; set; }
    public DateTimeOffset? OccurredAt { get; set; }
    public DateTimeOffset? NextFollowUpAt { get; set; }
    public bool Completed { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Lead? Lead { get; set; }
}