using System.ComponentModel.DataAnnotations;

namespace MenuQr.Api.Application.DTOs;

public sealed record RegisterRequest(
    [Required, MinLength(2), MaxLength(120)] string FullName,
    [Required, EmailAddress, MaxLength(180)] string Email,
    [Required, MinLength(6), MaxLength(100)] string Password
);

public sealed record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password
);

public sealed record UserProfileResponse(
    Guid Id,
    string FullName,
    string Email,
    string? AvatarUrl,
    DateTimeOffset CreatedAt
);

public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    UserProfileResponse User
);
