using Dapper;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;

namespace MenuQr.Api.Infrastructure.Persistence.Repositories;

public sealed class AuditEventRepository(IDbConnectionFactory db) : IAuditEventRepository
{
    public async Task AppendAsync(AuditEvent auditEvent, CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO public.audit_events (
                event_type, actor_user_id, restaurant_id, entity_id, payload, occurred_at
            )
            VALUES (
                @EventType, @ActorUserId, @RestaurantId, @EntityId, CAST(@PayloadJson AS jsonb), @OccurredAt
            );
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        await conn.ExecuteAsync(new CommandDefinition(sql, auditEvent, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<AuditEvent>> GetByRestaurantAsync(
        Guid restaurantId,
        int limit = 50,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, event_type, actor_user_id, restaurant_id, entity_id,
                   payload::text AS payload_json, occurred_at
            FROM public.audit_events
            WHERE restaurant_id = @RestaurantId
            ORDER BY occurred_at DESC
            LIMIT @Limit;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        var rows = await conn.QueryAsync<AuditEvent>(
            new CommandDefinition(sql, new { RestaurantId = restaurantId, Limit = Math.Clamp(limit, 1, 200) }, cancellationToken: ct));
        return rows.AsList();
    }
}
