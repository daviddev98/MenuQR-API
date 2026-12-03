using System.ComponentModel.DataAnnotations;

namespace MenuQr.Api.Application.DTOs;

public sealed record CreateCategoryRequest(
    [Required, MinLength(1), MaxLength(100)] string Name,
    string? Description,
    bool IsActive = true
);

public sealed record UpdateCategoryRequest(
    [Required, MinLength(1), MaxLength(100)] string Name,
    string? Description,
    bool IsActive = true
);

public sealed record ReorderCategoryRequest(
    [Required, RegularExpression("^(up|down)$")] string Direction
);

public sealed record CategoryResponse(
    Guid Id,
    Guid RestaurantId,
    string Name,
    string Description,
    int SortOrder,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
