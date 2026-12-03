using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Domain.Entities;

namespace MenuQr.Api.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User> CreateAsync(User user, CancellationToken ct = default);
}

public interface IRestaurantRepository
{
    Task<IReadOnlyList<Restaurant>> GetByOwnerAsync(Guid ownerId, CancellationToken ct = default);
    Task<IReadOnlyList<RestaurantSummaryResponse>> GetSummariesByOwnerAsync(Guid ownerId, CancellationToken ct = default);
    Task<Restaurant?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Restaurant?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<bool> SlugExistsAsync(string slug, Guid? excludeRestaurantId = null, CancellationToken ct = default);
    Task<Restaurant> CreateWithDefaultsAsync(Restaurant restaurant, CancellationToken ct = default);
    Task<Restaurant?> UpdateAsync(Restaurant restaurant, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, Guid ownerId, CancellationToken ct = default);
}

public interface ICategoryRepository
{
    Task<IReadOnlyList<MenuCategory>> GetByRestaurantAsync(Guid restaurantId, bool onlyActive = false, CancellationToken ct = default);
    Task<MenuCategory?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<MenuCategory> CreateAsync(MenuCategory category, CancellationToken ct = default);
    Task<MenuCategory?> UpdateAsync(MenuCategory category, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, Guid restaurantId, CancellationToken ct = default);
    Task<bool> ReorderAsync(Guid restaurantId, Guid categoryId, string direction, CancellationToken ct = default);
}

public interface IMenuItemRepository
{
    Task<IReadOnlyList<MenuItem>> GetByRestaurantAsync(Guid restaurantId, bool onlyActiveCategories = false, CancellationToken ct = default);
    Task<MenuItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<MenuItem> CreateAsync(MenuItem item, CancellationToken ct = default);
    Task<MenuItem?> UpdateAsync(MenuItem item, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, Guid restaurantId, CancellationToken ct = default);
    Task<IReadOnlyList<DietaryTag>> GetAllDietaryTagsAsync(CancellationToken ct = default);
}

public interface IQrConfigRepository
{
    Task<QrConfig?> GetByRestaurantAsync(Guid restaurantId, CancellationToken ct = default);
    Task<QrConfig> UpsertAsync(QrConfig config, CancellationToken ct = default);
    Task<long> IncrementScanBySlugAsync(string slug, CancellationToken ct = default);
}

public interface IAuditEventRepository
{
    Task AppendAsync(AuditEvent auditEvent, CancellationToken ct = default);
    Task<IReadOnlyList<AuditEvent>> GetByRestaurantAsync(Guid restaurantId, int limit = 50, CancellationToken ct = default);
}
