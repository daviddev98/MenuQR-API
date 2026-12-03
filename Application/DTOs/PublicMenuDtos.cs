namespace MenuQr.Api.Application.DTOs;

public sealed record DietaryTagResponse(
    short Id,
    string Code,
    string Label,
    string Color
);

public sealed record PublicMenuResponse(
    RestaurantResponse Restaurant,
    IReadOnlyList<CategoryResponse> Categories,
    IReadOnlyList<MenuItemResponse> Items,
    IReadOnlyList<DietaryTagResponse> AvailableTags
);

public sealed record ScanQrRequest(string? TableNumber);

public sealed record ScanQrResponse(string Slug, long ScanCount);

public sealed record AuditEventResponse(
    long Id,
    string EventType,
    Guid? ActorUserId,
    Guid? RestaurantId,
    string? EntityId,
    string PayloadJson,
    DateTimeOffset OccurredAt
);
