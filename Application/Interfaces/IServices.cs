using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Domain.Entities;

namespace MenuQr.Api.Application.Interfaces;

public interface IJwtTokenService
{
    (string Token, DateTimeOffset ExpiresAt) GenerateToken(User user);
}

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<UserProfileResponse> GetProfileAsync(Guid userId, CancellationToken ct = default);
}

public interface IRestaurantService
{
    Task<IReadOnlyList<RestaurantResponse>> GetOwnerRestaurantsAsync(Guid ownerId, CancellationToken ct = default);
    Task<IReadOnlyList<RestaurantSummaryResponse>> GetOwnerSummariesAsync(Guid ownerId, CancellationToken ct = default);
    Task<RestaurantResponse> GetByIdAsync(Guid ownerId, Guid restaurantId, CancellationToken ct = default);
    Task<RestaurantResponse> CreateAsync(Guid ownerId, CreateRestaurantRequest request, CancellationToken ct = default);
    Task<RestaurantResponse> UpdateAsync(Guid ownerId, Guid restaurantId, UpdateRestaurantRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid ownerId, Guid restaurantId, CancellationToken ct = default);
}

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryResponse>> GetByRestaurantAsync(Guid ownerId, Guid restaurantId, CancellationToken ct = default);
    Task<CategoryResponse> CreateAsync(Guid ownerId, Guid restaurantId, CreateCategoryRequest request, CancellationToken ct = default);
    Task<CategoryResponse> UpdateAsync(Guid ownerId, Guid restaurantId, Guid categoryId, UpdateCategoryRequest request, CancellationToken ct = default);
    Task ReorderAsync(Guid ownerId, Guid restaurantId, Guid categoryId, string direction, CancellationToken ct = default);
    Task DeleteAsync(Guid ownerId, Guid restaurantId, Guid categoryId, CancellationToken ct = default);
}

public interface IMenuItemService
{
    Task<IReadOnlyList<MenuItemResponse>> GetByRestaurantAsync(Guid ownerId, Guid restaurantId, CancellationToken ct = default);
    Task<MenuItemResponse> CreateAsync(Guid ownerId, Guid restaurantId, CreateMenuItemRequest request, CancellationToken ct = default);
    Task<MenuItemResponse> UpdateAsync(Guid ownerId, Guid restaurantId, Guid itemId, UpdateMenuItemRequest request, CancellationToken ct = default);
    Task<MenuItemResponse> ToggleFlagsAsync(Guid ownerId, Guid restaurantId, Guid itemId, ToggleItemFlagsRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid ownerId, Guid restaurantId, Guid itemId, CancellationToken ct = default);
}

public interface IQrService
{
    Task<QrConfigResponse> GetConfigAsync(Guid ownerId, Guid restaurantId, CancellationToken ct = default);
    Task<QrConfigResponse> UpdateConfigAsync(Guid ownerId, Guid restaurantId, UpdateQrConfigRequest request, CancellationToken ct = default);
}

public interface IPublicMenuService
{
    Task<PublicMenuResponse> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<ScanQrResponse> RecordScanAsync(string slug, string? tableNumber, CancellationToken ct = default);
}

public interface IAuditEventService
{
    Task<IReadOnlyList<AuditEventResponse>> GetRestaurantEventsAsync(Guid ownerId, Guid restaurantId, int limit = 50, CancellationToken ct = default);
}
