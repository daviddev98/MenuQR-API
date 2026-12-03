using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;
using MenuQr.Api.Domain.Events;
using MenuQr.Api.Domain.Exceptions;

namespace MenuQr.Api.Application.Services;

public sealed class MenuItemService(
    IRestaurantRepository restaurants,
    ICategoryRepository categories,
    IMenuItemRepository items,
    IDomainEventDispatcher events) : IMenuItemService
{
    public async Task<IReadOnlyList<MenuItemResponse>> GetByRestaurantAsync(
        Guid ownerId,
        Guid restaurantId,
        CancellationToken ct = default)
    {
        await EnsureOwnerAsync(ownerId, restaurantId, ct);
        var list = await items.GetByRestaurantAsync(restaurantId, false, ct);
        return list.Select(i => i.ToDto()).ToList();
    }

    public async Task<MenuItemResponse> CreateAsync(
        Guid ownerId,
        Guid restaurantId,
        CreateMenuItemRequest request,
        CancellationToken ct = default)
    {
        await EnsureOwnerAsync(ownerId, restaurantId, ct);
        await EnsureCategoryBelongsToRestaurantAsync(restaurantId, request.CategoryId, ct);

        var created = await items.CreateAsync(new MenuItem
        {
            RestaurantId = restaurantId,
            CategoryId = request.CategoryId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Price = request.Price,
            ImageUrl = request.ImageUrl?.Trim() ?? string.Empty,
            IsAvailable = request.IsAvailable,
            IsFeatured = request.IsFeatured,
            PrepTimeMinutes = request.PrepTimeMinutes,
            TagCodes = request.TagCodes ?? []
        }, ct);

        await events.DispatchAsync(
            new MenuItemChangedEvent("created", ownerId, restaurantId, created.Id, created.Name, created.Price, DateTimeOffset.UtcNow),
            ct);

        return created.ToDto();
    }

    public async Task<MenuItemResponse> UpdateAsync(
        Guid ownerId,
        Guid restaurantId,
        Guid itemId,
        UpdateMenuItemRequest request,
        CancellationToken ct = default)
    {
        await EnsureOwnerAsync(ownerId, restaurantId, ct);
        await EnsureCategoryBelongsToRestaurantAsync(restaurantId, request.CategoryId, ct);

        var updated = await items.UpdateAsync(new MenuItem
        {
            Id = itemId,
            RestaurantId = restaurantId,
            CategoryId = request.CategoryId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Price = request.Price,
            ImageUrl = request.ImageUrl?.Trim() ?? string.Empty,
            IsAvailable = request.IsAvailable,
            IsFeatured = request.IsFeatured,
            PrepTimeMinutes = request.PrepTimeMinutes,
            TagCodes = request.TagCodes ?? []
        }, ct) ?? throw new NotFoundException("Platillo no encontrado.");

        await events.DispatchAsync(
            new MenuItemChangedEvent("updated", ownerId, restaurantId, updated.Id, updated.Name, updated.Price, DateTimeOffset.UtcNow),
            ct);

        return updated.ToDto();
    }

    public async Task<MenuItemResponse> ToggleFlagsAsync(
        Guid ownerId,
        Guid restaurantId,
        Guid itemId,
        ToggleItemFlagsRequest request,
        CancellationToken ct = default)
    {
        await EnsureOwnerAsync(ownerId, restaurantId, ct);
        var existing = await items.GetByIdAsync(itemId, ct);
        if (existing is null || existing.RestaurantId != restaurantId)
        {
            throw new NotFoundException("Platillo no encontrado.");
        }

        if (request.IsAvailable.HasValue) existing.IsAvailable = request.IsAvailable.Value;
        if (request.IsFeatured.HasValue) existing.IsFeatured = request.IsFeatured.Value;

        var updated = await items.UpdateAsync(existing, ct)
            ?? throw new NotFoundException("Platillo no encontrado.");

        await events.DispatchAsync(
            new MenuItemChangedEvent("flags_updated", ownerId, restaurantId, updated.Id, updated.Name, updated.Price, DateTimeOffset.UtcNow),
            ct);

        return updated.ToDto();
    }

    public async Task DeleteAsync(
        Guid ownerId,
        Guid restaurantId,
        Guid itemId,
        CancellationToken ct = default)
    {
        await EnsureOwnerAsync(ownerId, restaurantId, ct);
        var existing = await items.GetByIdAsync(itemId, ct);
        if (existing is null || existing.RestaurantId != restaurantId)
        {
            throw new NotFoundException("Platillo no encontrado.");
        }

        await items.DeleteAsync(itemId, restaurantId, ct);

        await events.DispatchAsync(
            new MenuItemChangedEvent("deleted", ownerId, restaurantId, existing.Id, existing.Name, existing.Price, DateTimeOffset.UtcNow),
            ct);
    }

    private async Task EnsureOwnerAsync(Guid ownerId, Guid restaurantId, CancellationToken ct)
    {
        var rest = await restaurants.GetByIdAsync(restaurantId, ct)
            ?? throw new NotFoundException("Restaurante no encontrado.");
        if (rest.OwnerId != ownerId)
        {
            throw new ForbiddenException("No tienes permiso para acceder a este restaurante.");
        }
    }

    private async Task EnsureCategoryBelongsToRestaurantAsync(Guid restaurantId, Guid categoryId, CancellationToken ct)
    {
        var cat = await categories.GetByIdAsync(categoryId, ct);
        if (cat is null || cat.RestaurantId != restaurantId)
        {
            throw new ValidationException("La categoría seleccionada no pertenece a este restaurante.");
        }
    }
}
