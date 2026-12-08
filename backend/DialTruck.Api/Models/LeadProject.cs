using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.Models;

public sealed class LeadProject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LeadId { get; set; }
    [Required, StringLength(180)] public string ProjectName { get; set; } = string.Empty;
    [StringLength(80)] public string ProjectType { get; set; } = "Residential";
    [StringLength(40)] public string ProjectStatus { get; set; } = "Unknown";
    [StringLength(250)] public string? Address { get; set; }
    [StringLength(120)] public string? Area { get; set; }
    [StringLength(120)] public string City { get; set; } = string.Empty;
    [StringLength(300)] public string? SourceUrl { get; set; }
    [StringLength(60)] public string Source { get; set; } = "Manual";
    public DateTimeOffset? LastVerifiedAt { get; set; }
    [StringLength(1500)] public string? Notes { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Lead? Lead { get; set; }
}