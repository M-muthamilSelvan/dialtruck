
using DialTruck.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/admin/payments")]
[Authorize(Roles = "Admin")]
public sealed class AdminPaymentsController : ControllerBase
{
    private readonly DialTruckDbContext _db;

    public AdminPaymentsController(DialTruckDbContext db)
    {
        _db = db;
    }

    // GET: api/admin/payments
    [HttpGet]
    public async Task<IActionResult> GetPayments(
        CancellationToken cancellationToken)
    {
        var payments = await (
            from payment in _db.PaymentTransactions.AsNoTracking()
            join booking in _db.ServiceBookings.AsNoTracking()
                on payment.BookingId equals booking.Id
            join user in _db.Users.AsNoTracking()
                on payment.CustomerId equals user.Id
                into userGroup
            from customer in userGroup.DefaultIfEmpty()
            orderby payment.CreatedAt descending
            select new
            {
                payment.Id,
                payment.BookingId,
                payment.CustomerId,
                CustomerName = customer == null
                    ? "Unknown"
                    : customer.FullName,
                CustomerEmail = customer == null
                    ? ""
                    : customer.Email,
                BookingService = booking.ServiceName,
                BookingAddress = booking.Address,
                BookingArea = booking.Area,
                payment.RazorpayOrderId,
                payment.RazorpayPaymentId,
                payment.Status,
                Amount = payment.AmountInPaise / 100m,
                payment.Currency,
                payment.CreatedAt,
                payment.PaidAt
            })
            .ToListAsync(cancellationToken);

        var paidPayments = payments
            .Where(p => p.Status == "Paid")
            .ToList();

        return Ok(new
        {
            totalTransactions = payments.Count,
            paidTransactions = paidPayments.Count,
            pendingTransactions = payments.Count(
                p => p.Status == "Created" ||
                     p.Status == "Pending"),
            failedTransactions = payments.Count(
                p => p.Status == "Failed"),
            totalRevenue = paidPayments.Sum(p => p.Amount),
            payments
        });
    }
}
