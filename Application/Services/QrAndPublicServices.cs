using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;
using MenuQr.Api.Domain.Events;
using MenuQr.Api.Domain.Exceptions;

namespace MenuQr.Api.Application.Services;

public sealed class QrService(
    IRestaurantRepository restaurants,
    IQrConfigRepository qrConfigs,
    IDomainEventDispatcher events) : IQrService
{
    public async Task<QrConfigResponse> GetConfigAsync(Guid ownerId, Guid restaurantId, CancellationToken ct = default)
    {
        var rest = await EnsureOwnerAsync(ownerId, restaurantId, ct);
        var config = await qrConfigs.GetByRestaurantAsync(restaurantId, ct);

        if (config is null)
        {
            config = await qrConfigs.UpsertAsync(new QrConfig
            {
                RestaurantId = restaurantId,
                Label = "Menú Principal",
                FrameText = $"Escanea para ver el menú de {rest.Name}"
            }, ct);
        }

        return config.ToDto();
    }

    public async Task<QrConfigResponse> UpdateConfigAsync(
        Guid ownerId,
        Guid restaurantId,
        UpdateQrConfigRequest request,
        CancellationToken ct = default)
    {
        await EnsureOwnerAsync(ownerId, restaurantId, ct);

        var updated = await qrConfigs.UpsertAsync(new QrConfig
        {
            RestaurantId = restaurantId,
            Label = request.Label.Trim(),
            TableNumber = request.TableNumber?.Trim() ?? string.Empty,
            FgColor = request.FgColor.Trim(),
            BgColor = request.BgColor.Trim(),
            IncludeFrame = request.IncludeFrame,
            FrameText = request.FrameText.Trim()
        }, ct);

        await events.DispatchAsync(
            new QrConfigUpdatedEvent(ownerId, restaurantId, updated.Label, updated.TableNumber, DateTimeOffset.UtcNow),
            ct);

        return updated.ToDto();
    }

    private async Task<Restaurant> EnsureOwnerAsync(Guid ownerId, Guid restaurantId, CancellationToken ct)
    {
        var rest = await restaurants.GetByIdAsync(restaurantId, ct)
            ?? throw new NotFoundException("Restaurante no encontrado.");
        if (rest.OwnerId != ownerId)
        {
            throw new ForbiddenException("No tienes permiso para acceder a este restaurante.");
        }
        return rest;
    }
}

public sealed class PublicMenuService(
    IRestaurantRepository restaurants,
    ICategoryRepository categories,
    IMenuItemRepository items,
    IQrConfigRepository qrConfigs,
    IDomainEventDispatcher events) : IPublicMenuService
{
    public async Task<PublicMenuResponse> GetBySlugAsync(string slug, CancellationToken ct = default)
    {
        var restaurant = await restaurants.GetBySlugAsync(slug.Trim().ToLowerInvariant(), ct)
            ?? throw new NotFoundException("Menú no encontrado.");

        var activeCategories = await categories.GetByRestaurantAsync(restaurant.Id, onlyActive: true, ct);
        var activeItems = await items.GetByRestaurantAsync(restaurant.Id, onlyActiveCategories: true, ct);
        var tags = await items.GetAllDietaryTagsAsync(ct);

        return new PublicMenuResponse(
            restaurant.ToDto(),
            activeCategories.Select(c => c.ToDto()).ToList(),
            activeItems.Select(i => i.ToDto()).ToList(),
            tags.Select(t => t.ToDto()).ToList());
    }

    public async Task<ScanQrResponse> RecordScanAsync(string slug, string? tableNumber, CancellationToken ct = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();
        var restaurant = await restaurants.GetBySlugAsync(normalizedSlug, ct)
            ?? throw new NotFoundException("Restaurante no encontrado.");

        if (!restaurant.IsActive)
        {
            return new ScanQrResponse(normalizedSlug, 0);
        }

        var count = await qrConfigs.IncrementScanBySlugAsync(normalizedSlug, ct);

        await events.DispatchAsync(
            new QrScannedEvent(restaurant.Id, normalizedSlug, tableNumber?.Trim(), count, DateTimeOffset.UtcNow),
            ct);

        return new ScanQrResponse(normalizedSlug, count);
    }
}

public sealed class AuditEventService(
    IRestaurantRepository restaurants,
    IAuditEventRepository auditEvents) : IAuditEventService
{
    public async Task<IReadOnlyList<AuditEventResponse>> GetRestaurantEventsAsync(
        Guid ownerId,
        Guid restaurantId,
        int limit = 50,
        CancellationToken ct = default)
    {
        var rest = await restaurants.GetByIdAsync(restaurantId, ct)
            ?? throw new NotFoundException("Restaurante no encontrado.");
        if (rest.OwnerId != ownerId)
        {
            throw new ForbiddenException("No tienes permiso para acceder a este restaurante.");
        }

        var list = await auditEvents.GetByRestaurantAsync(restaurantId, limit, ct);
        return list.Select(e => e.ToDto()).ToList();
    }
}
