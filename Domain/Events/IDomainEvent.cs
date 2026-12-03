namespace MenuQr.Api.Domain.Events;

public interface IDomainEvent
{
    string EventType { get; }
    Guid? ActorUserId { get; }
    Guid? RestaurantId { get; }
    string? EntityId { get; }
    DateTimeOffset OccurredAt { get; }
}

public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken = default);
}

public interface IDomainEventDispatcher
{
    Task DispatchAsync<TEvent>(TEvent domainEvent, CancellationToken cancellationToken = default)
        where TEvent : IDomainEvent;
}
