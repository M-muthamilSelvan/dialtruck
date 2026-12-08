
using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.DTOs;

public sealed class CreateBookingRequest
{
    [Required, MaxLength(120)]
    public string ServiceName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string PropertyType { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Area { get; set; } = string.Empty;

    [MaxLength(10)]
    public string? PostalCode { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public DateTime? PreferredDate { get; set; }
}
