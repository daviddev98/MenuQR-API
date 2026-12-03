using System.ComponentModel.DataAnnotations;

namespace MenuQr.Api.Application.DTOs;

public sealed record CreateRestaurantRequest(
    [Required, MinLength(2), MaxLength(120)] string Name,
    string? Slug,
    string? Description,
    string? CuisineType,
    string? LogoUrl,
    string? CoverUrl,
    [RegularExpression("^#[0-9A-Fa-f]{6}$")] string? PrimaryColor,
    [StringLength(3, MinimumLength = 3)] string? CurrencyCode,
    [MaxLength(6)] string? CurrencySymbol,
    string? Phone,
    string? Whatsapp,
    string? Address,
    string? OpeningHours
);

public sealed record UpdateRestaurantRequest(
    [Required, MinLength(2), MaxLength(120)] string Name,
    [Required] string Slug,
    string? Description,
    string? CuisineType,
    string? LogoUrl,
    string? CoverUrl,
    [Required, RegularExpression("^#[0-9A-Fa-f]{6}$")] string PrimaryColor,
    [Required, StringLength(3, MinimumLength = 3)] string CurrencyCode,
    [Required, MaxLength(6)] string CurrencySymbol,
    string? Phone,
    string? Whatsapp,
    string? Address,
    string? OpeningHours,
    bool IsActive
);

public sealed record RestaurantResponse(
    Guid Id,
    Guid OwnerId,
    string Name,
    string Slug,
    string Description,
    string CuisineType,
    string LogoUrl,
    string CoverUrl,
    string PrimaryColor,
    string CurrencyCode,
    string CurrencySymbol,
    string Phone,
    string Whatsapp,
    string Address,
    string OpeningHours,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);

public sealed record RestaurantSummaryResponse(
    Guid Id,
    string Name,
    string Slug,
    bool IsActive,
    int TotalCategories,
    int TotalItems,
    int AvailableItems,
    long ScanCount
);
