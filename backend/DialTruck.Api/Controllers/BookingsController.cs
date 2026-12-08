
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using DialTruck.Api.Data;
using DialTruck.Api.DTOs;
using DialTruck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public sealed class BookingsController : ControllerBase
{
    private readonly DialTruckDbContext _db;

    public BookingsController(DialTruckDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateBookingRequest request,
        CancellationToken cancellationToken)
    {
        var customerId =
            User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Unauthorized();
        }

        if (request.PreferredDate.HasValue &&
            request.PreferredDate.Value <= DateTime.UtcNow)
        {
            return BadRequest(new
            {
                message = "Preferred date must be in the future."
            });
        }

        var booking = new ServiceBooking
        {
            CustomerId = customerId,
            ServiceName = request.ServiceName.Trim(),
            PropertyType = request.PropertyType.Trim(),
            Address = request.Address.Trim(),
            Area = request.Area.Trim(),
            PostalCode = request.PostalCode?.Trim(),
            Description = request.Description?.Trim(),
            PreferredDate = request.PreferredDate,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        _db.ServiceBookings.Add(booking);

        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetMyBookings),
            new { id = booking.Id },
            new
            {
                booking.Id,
                booking.ServiceName,
                booking.PropertyType,
                booking.Area,
                booking.PreferredDate,
                booking.Status,
                booking.CreatedAt,
                message = "Booking request submitted successfully."
            });
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings(
        CancellationToken cancellationToken)
    {
        var customerId =
            User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Unauthorized();
        }

        var bookings = await _db.ServiceBookings
            .AsNoTracking()
            .Where(b => b.CustomerId == customerId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new
            {
                b.Id,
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
}
