
namespace DialTruck.Api.DTOs;

public sealed record AuthResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string FullName,
    string Email,
    string[] Roles);
