
using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DialTruck.Api.Data;
using DialTruck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public sealed class PaymentsController : ControllerBase
{
    private readonly DialTruckDbContext _db;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public PaymentsController(
        DialTruckDbContext db,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _db = db;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    private string? CurrentCustomerId =>
        User.FindFirstValue("sub")
        ?? User.FindFirstValue(
            System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)
        ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

    private string? KeyId => _configuration["Razorpay:KeyId"];

    private string? KeySecret => _configuration["Razorpay:KeySecret"];

    // POST /api/payments/bookings/{bookingId}/order
    [HttpPost("bookings/{bookingId:guid}/order")]
    public async Task<IActionResult> CreateOrder(
        Guid bookingId,
        CancellationToken cancellationToken)
    {
        var customerId = CurrentCustomerId;

        if (string.IsNullOrWhiteSpace(customerId))
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(KeyId) ||
            string.IsNullOrWhiteSpace(KeySecret))
        {
            return StatusCode(503, new
            {
                message = "Payment gateway is not configured."
            });
        }

        var booking = await _db.ServiceBookings
            .AsNoTracking()
            .FirstOrDefaultAsync(
                b => b.Id == bookingId &&
                     b.CustomerId == customerId,
                cancellationToken);

        if (booking is null)
            return NotFound(new { message = "Booking not found." });

        if (booking.Status is "Cancelled" or "Completed")
        {
            return BadRequest(new
            {
                message = "This booking cannot be paid for."
            });
        }

        if (booking.QuotedAmount is null ||
            booking.QuotedAmount <= 0)
        {
            return BadRequest(new
            {
                message = "An approved quotation is required before payment."
            });
        }

        var amountInPaise = checked(
            decimal.ToInt64(
                decimal.Round(
                    booking.QuotedAmount.Value * 100m,
                    0,
                    MidpointRounding.AwayFromZero)));

        var client = _httpClientFactory.CreateClient("Razorpay");

        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{KeyId}:{KeySecret}"));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", credentials);

        var receipt = $"dt_{Guid.NewGuid():N}";

        var orderPayload = new
        {
            amount = amountInPaise,
            currency = "INR",
            receipt,
            notes = new
            {
                bookingId = booking.Id.ToString(),
                customerId
            }
        };

        using var response = await client.PostAsJsonAsync(
            "orders",
            orderPayload,
            cancellationToken);

         if (!response.IsSuccessStatusCode)
{
    var razorpayError = await response.Content
        .ReadAsStringAsync(cancellationToken);

    // Log the response on the backend, never log API secrets.
    Console.Error.WriteLine(
        $"Razorpay order creation failed. " +
        $"HTTP {(int)response.StatusCode}: {razorpayError}");

    return StatusCode(502, new
    {
        message = "Razorpay could not create the payment order.",
        gatewayStatusCode = (int)response.StatusCode
    });
}
        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(cancellationToken));

        var order = document.RootElement;

        var orderId = order.GetProperty("id").GetString();

        if (string.IsNullOrWhiteSpace(orderId))
        {
            return StatusCode(502, new
            {
                message = "Razorpay returned an invalid order."
            });
        }

        var payment = new PaymentTransaction
        {
            BookingId = booking.Id,
            CustomerId = customerId,
            RazorpayOrderId = orderId,
            AmountInPaise = amountInPaise,
            Currency = "INR",
            Status = "Created",
            CreatedAt = DateTime.UtcNow
        };

        _db.PaymentTransactions.Add(payment);
        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            payment.Id,
            orderId,
            amount = amountInPaise,
            currency = "INR",
            keyId = KeyId,
            bookingId = booking.Id,
            serviceName = booking.ServiceName
        });
    }

// GET /api/payments/my
// Returns only the authenticated customer's payment history.
[HttpGet("my")]
public async Task<IActionResult> GetMyPayments(
    CancellationToken cancellationToken)
{
    var customerId = CurrentCustomerId;

    if (string.IsNullOrWhiteSpace(customerId))
    {
        return Unauthorized(new
        {
            message = "Please log in to view payment history."
        });
    }

    var payments = await (
        from payment in _db.PaymentTransactions.AsNoTracking()
        join booking in _db.ServiceBookings.AsNoTracking()
            on payment.BookingId equals booking.Id
        where payment.CustomerId == customerId
              && booking.CustomerId == customerId
        orderby payment.CreatedAt descending
        select new
        {
            paymentId = payment.Id,
            bookingId = booking.Id,
            bookingService = booking.ServiceName,
            bookingStatus = booking.Status,
            bookingAddress = booking.Address,
            bookingArea = booking.Area,
            razorpayOrderId = payment.RazorpayOrderId,
            razorpayPaymentId = payment.RazorpayPaymentId,
            amount = payment.AmountInPaise / 100m,
            currency = payment.Currency,
            status = payment.Status,
            createdAt = payment.CreatedAt,
            paidAt = payment.PaidAt
        }
    ).ToListAsync(cancellationToken);

    return Ok(payments);
}


    // POST /api/payments/verify
    [HttpPost("verify")]
    public async Task<IActionResult> VerifyPayment(
        [FromBody] VerifyPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var customerId = CurrentCustomerId;

        if (string.IsNullOrWhiteSpace(customerId))
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(KeySecret))
        {
            return StatusCode(503, new
            {
                message = "Payment gateway is not configured."
            });
        }

        if (string.IsNullOrWhiteSpace(request.OrderId) ||
            string.IsNullOrWhiteSpace(request.PaymentId) ||
            string.IsNullOrWhiteSpace(request.Signature))
        {
            return BadRequest(new
            {
                message = "Order ID, payment ID and signature are required."
            });
        }

        var payment = await _db.PaymentTransactions
            .FirstOrDefaultAsync(
                p => p.RazorpayOrderId == request.OrderId &&
                     p.CustomerId == customerId,
                cancellationToken);

        if (payment is null)
            return NotFound(new { message = "Payment order not found." });

        if (payment.Status == "Paid")
        {
            if (payment.RazorpayPaymentId == request.PaymentId)
                return Ok(new { message = "Payment already verified." });

            return Conflict(new
            {
                message = "This order has already been paid."
            });
        }

        var payload = $"{request.OrderId}|{request.PaymentId}";

        using var hmac = new HMACSHA256(
            Encoding.UTF8.GetBytes(KeySecret));

        var expectedSignature = Convert.ToHexString(
                hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)))
            .ToLowerInvariant();

        byte[] expectedBytes;
        byte[] suppliedBytes;

        try
        {
            expectedBytes = Convert.FromHexString(expectedSignature);
            suppliedBytes = Convert.FromHexString(request.Signature);
        }
        catch (FormatException)
        {
            return BadRequest(new { message = "Invalid payment signature." });
        }

        if (expectedBytes.Length != suppliedBytes.Length ||
            !CryptographicOperations.FixedTimeEquals(
                expectedBytes, suppliedBytes))
        {
            return BadRequest(new
            {
                message = "Payment signature verification failed."
            });
        }

        // A valid checkout signature proves the order/payment pair.
        // Confirm the gateway's payment state before treating it as captured.
        var client = _httpClientFactory.CreateClient("Razorpay");

        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{KeyId}:{KeySecret}"));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", credentials);

        using var gatewayResponse = await client.GetAsync(
            $"payments/{Uri.EscapeDataString(request.PaymentId)}",
            cancellationToken);

        if (!gatewayResponse.IsSuccessStatusCode)
        {
            return StatusCode(502, new
            {
                message = "Unable to confirm payment status with Razorpay."
            });
        }

        using var gatewayDocument = JsonDocument.Parse(
            await gatewayResponse.Content.ReadAsStringAsync(
                cancellationToken));

        var gatewayPayment = gatewayDocument.RootElement;

        var gatewayOrderId =
            gatewayPayment.GetProperty("order_id").GetString();

        var gatewayStatus =
            gatewayPayment.GetProperty("status").GetString();

        var gatewayAmount =
            gatewayPayment.GetProperty("amount").GetInt64();

        var gatewayCurrency =
            gatewayPayment.GetProperty("currency").GetString();

        if (gatewayOrderId != payment.RazorpayOrderId ||
            gatewayAmount != payment.AmountInPaise ||
            gatewayCurrency != payment.Currency)
        {
            return BadRequest(new
            {
                message = "Payment details do not match the order."
            });
        }

        if (gatewayStatus != "captured")
        {
            return Conflict(new
            {
                message = "Payment is not captured yet.",
                paymentStatus = gatewayStatus
            });
        }

        payment.RazorpayPaymentId = request.PaymentId;
payment.Status = "Paid";
payment.PaidAt = DateTime.UtcNow;

// Update the associated booking after payment verification.
var booking = await _db.ServiceBookings
    .FirstOrDefaultAsync(
        b => b.Id == payment.BookingId &&
             b.CustomerId == customerId,
        cancellationToken);

if (booking is null)
{
    return NotFound(new
    {
        message = "Associated booking not found."
    });
}

booking.Status = "Paid";

// Save both status changes together.
await _db.SaveChangesAsync(cancellationToken);
        return Ok(new
        {
            message = "Payment verified successfully.",
            paymentId = payment.Id,
            orderId = payment.RazorpayOrderId,
            razorpayPaymentId = payment.RazorpayPaymentId,
            amount = payment.AmountInPaise,
            currency = payment.Currency,
            status = payment.Status
        });
    }
}

public sealed class VerifyPaymentRequest
{
    public string OrderId { get; set; } = string.Empty;
    public string PaymentId { get; set; } = string.Empty;
    public string Signature { get; set; } = string.Empty;
}
