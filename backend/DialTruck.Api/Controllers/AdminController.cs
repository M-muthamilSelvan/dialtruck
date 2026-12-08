
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using DialTruck.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminController : ControllerBase
{
    private readonly DialTruckDbContext _db;

    public AdminController(DialTruckDbContext db)
    {
        _db = db;
    }

    // GET: api/admin/bookings
    // Only authenticated Admin users can view all bookings.
    [HttpGet("bookings")]
    public async Task<IActionResult> GetAllBookings(
        CancellationToken cancellationToken)
    {
        var bookings = await _db.ServiceBookings
            .AsNoTracking()
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new
            {
                b.Id,
                b.CustomerId,
                b.ServiceName,
                b.PropertyType,
                b.Address,
                b.Area,
                b.PostalCode,
                b.Description,
                b.PreferredDate,
                b.Status,
                b.QuotedAmount,
                b.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(bookings);
    }

    // PUT: api/admin/bookings/{id}/approve
    // Saves the quotation and approves the booking.
    [HttpPut("bookings/{id:guid}/approve")]
    public async Task<IActionResult> ApproveBooking(
        Guid id,
        [FromBody] ApproveBookingRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var adminId =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(adminId))
        {
            return Unauthorized(new
            {
                message = "Admin identity could not be determined."
            });
        }

        var booking = await _db.ServiceBookings
            .FirstOrDefaultAsync(
                b => b.Id == id,
                cancellationToken);

        if (booking is null)
        {
            return NotFound(new
            {
                message = "Booking not found."
            });
        }

        if (booking.Status.Equals(
                "Cancelled",
                StringComparison.OrdinalIgnoreCase) ||
            booking.Status.Equals(
                "Rejected",
                StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "Cancelled or rejected bookings cannot be approved."
            });
        }

        booking.QuotedAmount = decimal.Round(
            request.QuotedAmount,
            2,
            MidpointRounding.AwayFromZero);

        booking.Status = "Approved";

        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Booking approved and quotation saved.",
            booking.Id,
            booking.ServiceName,
            booking.Status,
            booking.QuotedAmount
        });
    }

    // PUT: api/admin/bookings/{id}/reject
    [HttpPut("bookings/{id:guid}/reject")]
    public async Task<IActionResult> RejectBooking(
        Guid id,
        CancellationToken cancellationToken)
    {
        var booking = await _db.ServiceBookings
            .FirstOrDefaultAsync(
                b => b.Id == id,
                cancellationToken);

        if (booking is null)
        {
            return NotFound(new
            {
                message = "Booking not found."
            });
        }

        if (booking.Status.Equals(
                "Completed",
                StringComparison.OrdinalIgnoreCase) ||
            booking.Status.Equals(
                "Paid",
                StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "A completed or paid booking cannot be rejected."
            });
        }

        booking.Status = "Rejected";

        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Booking rejected.",
            booking.Id,
            booking.Status
        });
    }
}

public sealed class ApproveBookingRequest
{
    [Required]
    [Range(typeof(decimal), "0.01", "999999999.99")]
    public decimal QuotedAmount { get; set; }
}