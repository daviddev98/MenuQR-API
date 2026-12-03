using System.Text.Json;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;
using MenuQr.Api.Domain.Events;

namespace MenuQr.Api.Infrastructure.Events;

public sealed class DomainEventDispatcher(
    IServiceProvider serviceProvider,
    ILogger<DomainEventDispatcher> logger) : IDomainEventDispatcher
{
    public async Task DispatchAsync<TEvent>(TEvent domainEvent, CancellationToken cancellationToken = default)
        where TEvent : IDomainEvent
    {
        var specificHandlers = serviceProvider.GetServices<IDomainEventHandler<TEvent>>();
        foreach (var handler in specificHandlers)
        {
            await handler.HandleAsync(domainEvent, cancellationToken);
        }

        // Los manejadores globales (como auditoria) reciben todo evento de dominio
        var globalHandlers = serviceProvider.GetServices<IDomainEventHandler<IDomainEvent>>();
        foreach (var handler in globalHandlers)
        {
            try
            {
                await handler.HandleAsync(domainEvent, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error procesando evento {EventType}", domainEvent.EventType);
            }
        }
    }
}

public sealed class AuditDomainEventHandler(
    IAuditEventRepository auditRepository,
    ILogger<AuditDomainEventHandler> logger) : IDomainEventHandler<IDomainEvent>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task HandleAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Serialize(domainEvent, domainEvent.GetType(), JsonOptions);

        await auditRepository.AppendAsync(new AuditEvent
        {
            EventType = domainEvent.EventType,
            ActorUserId = domainEvent.ActorUserId,
            RestaurantId = domainEvent.RestaurantId,
            EntityId = domainEvent.EntityId,
            PayloadJson = payload,
            OccurredAt = domainEvent.OccurredAt
        }, cancellationToken);

        logger.LogInformation(
            "Evento registrado: {EventType} | Entity={EntityId} | Restaurant={RestaurantId}",
            domainEvent.EventType,
            domainEvent.EntityId,
            domainEvent.RestaurantId);
    }
}
