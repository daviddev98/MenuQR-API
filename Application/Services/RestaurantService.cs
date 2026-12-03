using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Application.Helpers;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;
using MenuQr.Api.Domain.Events;
using MenuQr.Api.Domain.Exceptions;

namespace MenuQr.Api.Application.Services;

public sealed class RestaurantService(
    IRestaurantRepository restaurants,
    IDomainEventDispatcher events) : IRestaurantService
{
    public async Task<IReadOnlyList<RestaurantResponse>> GetOwnerRestaurantsAsync(Guid ownerId, CancellationToken ct = default)
    {
        var items = await restaurants.GetByOwnerAsync(ownerId, ct);
        return items.Select(r => r.ToDto()).ToList();
    }

    public Task<IReadOnlyList<RestaurantSummaryResponse>> GetOwnerSummariesAsync(Guid ownerId, CancellationToken ct = default)
        => restaurants.GetSummariesByOwnerAsync(ownerId, ct);

    public async Task<RestaurantResponse> GetByIdAsync(Guid ownerId, Guid restaurantId, CancellationToken ct = default)
    {
        var restaurant = await EnsureOwnershipAsync(ownerId, restaurantId, ct);
        return restaurant.ToDto();
    }

    public async Task<RestaurantResponse> CreateAsync(Guid ownerId, CreateRestaurantRequest request, CancellationToken ct = default)
    {
        var baseSlug = SlugHelper.Slugify(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);
        if (string.IsNullOrEmpty(baseSlug)) baseSlug = "restaurante";

        var uniqueSlug = baseSlug;
        var suffix = 2;
        while (await restaurants.SlugExistsAsync(uniqueSlug, null, ct))
        {
            uniqueSlug = $"{baseSlug}-{suffix++}";
        }

        var entity = new Restaurant
        {
            OwnerId = ownerId,
            Name = request.Name.Trim(),
            Slug = uniqueSlug,
            Description = request.Description?.Trim() ?? string.Empty,
            CuisineType = string.IsNullOrWhiteSpace(request.CuisineType) ? "Restaurante" : request.CuisineType.Trim(),
            LogoUrl = request.LogoUrl?.Trim() ?? string.Empty,
            CoverUrl = request.CoverUrl?.Trim() ?? string.Empty,
            PrimaryColor = string.IsNullOrWhiteSpace(request.PrimaryColor) ? "#EA580C" : request.PrimaryColor.Trim(),
            CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "HNL" : request.CurrencyCode.Trim().ToUpperInvariant(),
            CurrencySymbol = string.IsNullOrWhiteSpace(request.CurrencySymbol) ? "L" : request.CurrencySymbol.Trim(),
            Phone = request.Phone?.Trim() ?? string.Empty,
            Whatsapp = request.Whatsapp?.Trim() ?? string.Empty,
            Address = request.Address?.Trim() ?? string.Empty,
            OpeningHours = request.OpeningHours?.Trim() ?? string.Empty,
            IsActive = true
        };

        var created = await restaurants.CreateWithDefaultsAsync(entity, ct);

        await events.DispatchAsync(
            new RestaurantCreatedEvent(ownerId, created.Id, created.Name, created.Slug, DateTimeOffset.UtcNow),
            ct);

        return created.ToDto();
    }

    public async Task<RestaurantResponse> UpdateAsync(
        Guid ownerId,
        Guid restaurantId,
        UpdateRestaurantRequest request,
        CancellationToken ct = default)
    {
        var existing = await EnsureOwnershipAsync(ownerId, restaurantId, ct);
        var cleanSlug = SlugHelper.Slugify(request.Slug);
        if (string.IsNullOrEmpty(cleanSlug))
        {
            throw new ValidationException("El slug no puede estar vacío.");
        }

        if (await restaurants.SlugExistsAsync(cleanSlug, restaurantId, ct))
        {
            throw new ConflictException("Ese slug ya está en uso por otro restaurante.");
        }

        existing.Name = request.Name.Trim();
        existing.Slug = cleanSlug;
        existing.Description = request.Description?.Trim() ?? string.Empty;
        existing.CuisineType = request.CuisineType?.Trim() ?? string.Empty;
        existing.LogoUrl = request.LogoUrl?.Trim() ?? string.Empty;
        existing.CoverUrl = request.CoverUrl?.Trim() ?? string.Empty;
        existing.PrimaryColor = request.PrimaryColor.Trim();
        existing.CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant();
        existing.CurrencySymbol = request.CurrencySymbol.Trim();
        existing.Phone = request.Phone?.Trim() ?? string.Empty;
        existing.Whatsapp = request.Whatsapp?.Trim() ?? string.Empty;
        existing.Address = request.Address?.Trim() ?? string.Empty;
        existing.OpeningHours = request.OpeningHours?.Trim() ?? string.Empty;
        existing.IsActive = request.IsActive;

        var updated = await restaurants.UpdateAsync(existing, ct)
            ?? throw new NotFoundException("Restaurante no encontrado.");

        await events.DispatchAsync(
            new RestaurantUpdatedEvent(ownerId, updated.Id, updated.Name, updated.Slug, updated.IsActive, DateTimeOffset.UtcNow),
            ct);

        return updated.ToDto();
    }

    public async Task DeleteAsync(Guid ownerId, Guid restaurantId, CancellationToken ct = default)
    {
        var existing = await EnsureOwnershipAsync(ownerId, restaurantId, ct);
        var deleted = await restaurants.DeleteAsync(restaurantId, ownerId, ct);
        if (!deleted) throw new NotFoundException("Restaurante no encontrado.");

        await events.DispatchAsync(
            new RestaurantDeletedEvent(ownerId, existing.Id, existing.Name, DateTimeOffset.UtcNow),
            ct);
    }

    internal async Task<Restaurant> EnsureOwnershipAsync(Guid ownerId, Guid restaurantId, CancellationToken ct)
    {
        var restaurant = await restaurants.GetByIdAsync(restaurantId, ct)
            ?? throw new NotFoundException("Restaurante no encontrado.");

        if (restaurant.OwnerId != ownerId)
        {
            throw new ForbiddenException("No tienes permiso para acceder a este restaurante.");
        }

        return restaurant;
    }
}
