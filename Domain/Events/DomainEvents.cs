namespace MenuQr.Api.Domain.Events;

public sealed record UserRegisteredEvent(
    Guid UserId,
    string Email,
    string FullName,
    DateTimeOffset OccurredAt
) : IDomainEvent
{
    public string EventType => "user.registered";
    public Guid? ActorUserId => UserId;
    public Guid? RestaurantId => null;
    public string? EntityId => UserId.ToString();
}

public sealed record RestaurantCreatedEvent(
    Guid OwnerId,
    Guid RestaurantIdValue,
    string Name,
    string Slug,
    DateTimeOffset OccurredAt
) : IDomainEvent
{
    public string EventType => "restaurant.created";
    public Guid? ActorUserId => OwnerId;
    public Guid? RestaurantId => RestaurantIdValue;
    public string? EntityId => RestaurantIdValue.ToString();
}

public sealed record RestaurantUpdatedEvent(
    Guid OwnerId,
    Guid RestaurantIdValue,
    string Name,
    string Slug,
    bool IsActive,
    DateTimeOffset OccurredAt
) : IDomainEvent
{
    public string EventType => "restaurant.updated";
    public Guid? ActorUserId => OwnerId;
    public Guid? RestaurantId => RestaurantIdValue;
    public string? EntityId => RestaurantIdValue.ToString();
}

public sealed record RestaurantDeletedEvent(
    Guid OwnerId,
    Guid RestaurantIdValue,
    string Name,
    DateTimeOffset OccurredAt
) : IDomainEvent
{
    public string EventType => "restaurant.deleted";
    public Guid? ActorUserId => OwnerId;
    public Guid? RestaurantId => null;
    public string? EntityId => RestaurantIdValue.ToString();
}

public sealed record CategoryChangedEvent(
    string Action,
    Guid OwnerId,
    Guid RestaurantIdValue,
    Guid CategoryId,
    string CategoryName,
    DateTimeOffset OccurredAt
) : IDomainEvent
{
    public string EventType => $"category.{Action}";
    public Guid? ActorUserId => OwnerId;
    public Guid? RestaurantId => RestaurantIdValue;
    public string? EntityId => CategoryId.ToString();
}

public sealed record MenuItemChangedEvent(
    string Action,
    Guid OwnerId,
    Guid RestaurantIdValue,
    Guid ItemId,
    string ItemName,
    decimal Price,
    DateTimeOffset OccurredAt
) : IDomainEvent
{
    public string EventType => $"menu_item.{Action}";
    public Guid? ActorUserId => OwnerId;
    public Guid? RestaurantId => RestaurantIdValue;
    public string? EntityId => ItemId.ToString();
}

public sealed record QrConfigUpdatedEvent(
    Guid OwnerId,
    Guid RestaurantIdValue,
    string Label,
    string TableNumber,
    DateTimeOffset OccurredAt
) : IDomainEvent
{
    public string EventType => "qr.config_updated";
    public Guid? ActorUserId => OwnerId;
    public Guid? RestaurantId => RestaurantIdValue;
    public string? EntityId => RestaurantIdValue.ToString();
}

public sealed record QrScannedEvent(
    Guid RestaurantIdValue,
    string Slug,
    string? TableNumber,
    long NewScanCount,
    DateTimeOffset OccurredAt
) : IDomainEvent
{
    public string EventType => "qr.scanned";
    public Guid? ActorUserId => null;
    public Guid? RestaurantId => RestaurantIdValue;
    public string? EntityId => Slug;
}
