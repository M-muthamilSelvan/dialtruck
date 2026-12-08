
using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.Models;

public sealed class Lead
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(180)]
    public string CompanyName { get; set; } = string.Empty;

    [StringLength(120)]
    public string? ContactPerson { get; set; }

    [StringLength(40)]
    public string? PhoneNumber { get; set; }

    [EmailAddress]
    [StringLength(180)]
    public string? Email { get; set; }

    [StringLength(80)]
    public string LeadType { get; set; } = "Apartment";

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(120)]
    public string? Area { get; set; }

    [StringLength(120)]
    public string City { get; set; } = string.Empty;

    [StringLength(12)]
    public string? PostalCode { get; set; }

    [StringLength(60)]
    public string Source { get; set; } = "Manual";

    [StringLength(40)]
    public string Status { get; set; } = "New";

    [StringLength(30)]
    public string Priority { get; set; } = "Medium";

    [StringLength(2000)]
    public string? Notes { get; set; }

    public DateTimeOffset? NextFollowUpAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; } =
        DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } =
        DateTimeOffset.UtcNow;
}
