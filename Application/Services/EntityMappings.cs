using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Domain.Entities;

namespace MenuQr.Api.Application.Services;

internal static class EntityMappings
{
    public static UserProfileResponse ToDto(this User user) => new(
        user.Id,
        user.FullName,
        user.Email,
        user.AvatarUrl,
        user.CreatedAt);

    public static RestaurantResponse ToDto(this Restaurant r) => new(
        r.Id,
        r.OwnerId,
        r.Name,
        r.Slug,
        r.Description,
        r.CuisineType,
        r.LogoUrl,
        r.CoverUrl,
        r.PrimaryColor,
        r.CurrencyCode.Trim(),
        r.CurrencySymbol,
        r.Phone,
        r.Whatsapp,
        r.Address,
        r.OpeningHours,
        r.IsActive,
        r.CreatedAt,
        r.UpdatedAt);

    public static CategoryResponse ToDto(this MenuCategory c) => new(
        c.Id,
        c.RestaurantId,
        c.Name,
        c.Description,
        c.SortOrder,
        c.IsActive,
        c.CreatedAt,
        c.UpdatedAt);

    public static MenuItemResponse ToDto(this MenuItem i) => new(
        i.Id,
        i.RestaurantId,
        i.CategoryId,
        i.Name,
        i.Description,
        i.Price,
        i.ImageUrl,
        i.IsAvailable,
        i.IsFeatured,
        i.PrepTimeMinutes,
        i.SortOrder,
        i.TagCodes,
        i.CreatedAt,
        i.UpdatedAt);

    public static QrConfigResponse ToDto(this QrConfig q) => new(
        q.Id,
        q.RestaurantId,
        q.Label,
        q.TableNumber,
        q.FgColor,
        q.BgColor,
        q.IncludeFrame,
        q.FrameText,
        q.ScanCount,
        q.UpdatedAt);

    public static DietaryTagResponse ToDto(this DietaryTag t) => new(
        t.Id,
        t.Code,
        t.Label,
        t.Color);

    public static AuditEventResponse ToDto(this AuditEvent e) => new(
        e.Id,
        e.EventType,
        e.ActorUserId,
        e.RestaurantId,
        e.EntityId,
        e.PayloadJson,
        e.OccurredAt);
}
