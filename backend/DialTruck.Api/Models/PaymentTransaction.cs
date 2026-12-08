
using System.ComponentModel.DataAnnotations;

namespace DialTruck.Api.Models;

public sealed class PaymentTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid BookingId { get; set; }

    [Required, MaxLength(100)]
    public string CustomerId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string RazorpayOrderId { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? RazorpayPaymentId { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Created";

    public long AmountInPaise { get; set; }

    [Required, MaxLength(3)]
    public string Currency { get; set; } = "INR";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? PaidAt { get; set; }
}
