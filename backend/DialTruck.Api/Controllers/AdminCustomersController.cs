using DialTruck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DialTruck.Api.Controllers;

[ApiController]
[Route("api/admin/customers")]
[Authorize(Roles = "Admin")]
public sealed class AdminCustomersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminCustomersController(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // GET: api/admin/customers
    [HttpGet]
    public async Task<IActionResult> GetCustomers(
        CancellationToken cancellationToken)
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .OrderByDescending(user => user.CreatedAt)
            .ToListAsync(cancellationToken);

        var customers = new List<object>();

        foreach (var user in users)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!await _userManager.IsInRoleAsync(user, "Customer"))
                continue;

            customers.Add(new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.CreatedAt,
                user.IsActive
            });
        }

        return Ok(customers);
    }

    // PUT: api/admin/customers/{id}/status
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateCustomerStatus(
        string id,
        [FromBody] UpdateCustomerStatusRequest request)
    {
        var adminId = _userManager.GetUserId(User);

        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest(new
            {
                message = "Customer ID is required."
            });
        }

        if (string.Equals(id, adminId, StringComparison.Ordinal))
        {
            return BadRequest(new
            {
                message = "You cannot change your own account status here."
            });
        }

        var customer = await _userManager.FindByIdAsync(id);

        if (customer is null ||
            !await _userManager.IsInRoleAsync(customer, "Customer"))
        {
            return NotFound(new
            {
                message = "Customer not found."
            });
        }

        customer.IsActive = request.IsActive;

        var result = await _userManager.UpdateAsync(customer);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                message = "Unable to update customer status.",
                errors = result.Errors.Select(error => error.Description)
            });
        }

        return Ok(new
        {
            message = request.IsActive
                ? "Customer account activated."
                : "Customer account deactivated.",
            customer.Id,
            customer.IsActive
        });
    }
}

public sealed class UpdateCustomerStatusRequest
{
    public bool IsActive { get; set; }
}
