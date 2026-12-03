using System.ComponentModel.DataAnnotations;

namespace MenuQr.Api.Application.DTOs;

public sealed record CreateMenuItemRequest(
    [Required] Guid CategoryId,
    [Required, MinLength(1), MaxLength(140)] string Name,
    string? Description,
    [Range(0, 999999.99)] decimal Price,
    string? ImageUrl,
    bool IsAvailable = true,
    bool IsFeatured = false,
    [Range(1, 600)] int? PrepTimeMinutes = null,
    List<string>? TagCodes = null
);

public sealed record UpdateMenuItemRequest(
    [Required] Guid CategoryId,
    [Required, MinLength(1), MaxLength(140)] string Name,
    string? Description,
    [Range(0, 999999.99)] decimal Price,
    string? ImageUrl,
    bool IsAvailable = true,
    bool IsFeatured = false,
    [Range(1, 600)] int? PrepTimeMinutes = null,
    List<string>? TagCodes = null
);

public sealed record ToggleItemFlagsRequest(
    bool? IsAvailable,
    bool? IsFeatured
);

public sealed record MenuItemResponse(
    Guid Id,
    Guid RestaurantId,
    Guid CategoryId,
    string Name,
    string Description,
    decimal Price,
    string ImageUrl,
    bool IsAvailable,
    bool IsFeatured,
    int? PrepTimeMinutes,
    int SortOrder,
    IReadOnlyList<string> TagCodes,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
