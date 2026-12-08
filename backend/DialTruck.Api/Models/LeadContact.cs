using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.Models;

public sealed class LeadContact
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LeadId { get; set; }
    [Required, StringLength(120)] public string FullName { get; set; } = string.Empty;
    [StringLength(120)] public string? RoleTitle { get; set; }
    [StringLength(40)] public string? PhoneNumber { get; set; }
    [EmailAddress, StringLength(180)] public string? Email { get; set; }
    [StringLength(300)] public string? SourceUrl { get; set; }
    [StringLength(30)] public string VerificationStatus { get; set; } = "Unverified";
    public bool IsPrimary { get; set; }
    public bool DoNotContact { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Lead? Lead { get; set; }
}