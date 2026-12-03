using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;
using MenuQr.Api.Domain.Events;
using MenuQr.Api.Domain.Exceptions;

namespace MenuQr.Api.Application.Services;

public sealed class CategoryService(
    IRestaurantRepository restaurants,
    ICategoryRepository categories,
    IDomainEventDispatcher events) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryResponse>> GetByRestaurantAsync(
        Guid ownerId,
        Guid restaurantId,
        CancellationToken ct = default)
    {
        await EnsureOwnerAsync(ownerId, restaurantId, ct);
        var list = await categories.GetByRestaurantAsync(restaurantId, false, ct);
        return list.Select(c => c.ToDto()).ToList();
    }

    public async Task<CategoryResponse> CreateAsync(
        Guid ownerId,
        Guid restaurantId,
        CreateCategoryRequest request,
        CancellationToken ct = default)
    {
        await EnsureOwnerAsync(ownerId, restaurantId, ct);

        var created = await categories.CreateAsync(new MenuCategory
        {
            RestaurantId = restaurantId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            IsActive = request.IsActive
        }, ct);

        await events.DispatchAsync(
            new CategoryChangedEvent("created", ownerId, restaurantId, created.Id, created.Name, DateTimeOffset.UtcNow),
            ct);

        return created.ToDto();
    }

    public async Task<CategoryResponse> UpdateAsync(
        Guid ownerId,
        Guid restaurantId,
        Guid categoryId,
        UpdateCategoryRequest request,
        CancellationToken ct = default)
    {
        await EnsureOwnerAsync(ownerId, restaurantId, ct);

        var updated = await categories.UpdateAsync(new MenuCategory
        {
            Id = categoryId,
            RestaurantId = restaurantId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            IsActive = request.IsActive
        }, ct) ?? throw new NotFoundException("Categoría no encontrada.");

        await events.DispatchAsync(
            new CategoryChangedEvent("updated", ownerId, restaurantId, updated.Id, updated.Name, DateTimeOffset.UtcNow),
            ct);

        return updated.ToDto();
    }

    public async Task ReorderAsync(
        Guid ownerId,
        Guid restaurantId,
        Guid categoryId,
        string direction,
        CancellationToken ct = default)
    {
        await EnsureOwnerAsync(ownerId, restaurantId, ct);
        var moved = await categories.ReorderAsync(restaurantId, categoryId, direction, ct);
        if (!moved)
        {
            throw new ValidationException("No se pudo cambiar el orden de la categoría.");
        }

        await events.DispatchAsync(
            new CategoryChangedEvent("reordered", ownerId, restaurantId, categoryId, direction, DateTimeOffset.UtcNow),
            ct);
    }

    public async Task DeleteAsync(
        Guid ownerId,
        Guid restaurantId,
        Guid categoryId,
        CancellationToken ct = default)
    {
        await EnsureOwnerAsync(ownerId, restaurantId, ct);
        var existing = await categories.GetByIdAsync(categoryId, ct);
        if (existing is null || existing.RestaurantId != restaurantId)
        {
            throw new NotFoundException("Categoría no encontrada.");
        }

        await categories.DeleteAsync(categoryId, restaurantId, ct);

        await events.DispatchAsync(
            new CategoryChangedEvent("deleted", ownerId, restaurantId, categoryId, existing.Name, DateTimeOffset.UtcNow),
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
}
