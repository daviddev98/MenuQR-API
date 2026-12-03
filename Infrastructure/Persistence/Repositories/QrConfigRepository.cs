using Dapper;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;

namespace MenuQr.Api.Infrastructure.Persistence.Repositories;

public sealed class QrConfigRepository(IDbConnectionFactory db) : IQrConfigRepository
{
    public async Task<QrConfig?> GetByRestaurantAsync(Guid restaurantId, CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, restaurant_id, label, table_number, fg_color, bg_color,
                   include_frame, frame_text, scan_count, created_at, updated_at
            FROM public.qr_configs
            WHERE restaurant_id = @RestaurantId;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<QrConfig>(
            new CommandDefinition(sql, new { RestaurantId = restaurantId }, cancellationToken: ct));
    }

    public async Task<QrConfig> UpsertAsync(QrConfig config, CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO public.qr_configs (
                restaurant_id, label, table_number, fg_color, bg_color, include_frame, frame_text
            )
            VALUES (
                @RestaurantId, @Label, @TableNumber, @FgColor, @BgColor, @IncludeFrame, @FrameText
            )
            ON CONFLICT (restaurant_id) DO UPDATE
            SET label = EXCLUDED.label,
                table_number = EXCLUDED.table_number,
                fg_color = EXCLUDED.fg_color,
                bg_color = EXCLUDED.bg_color,
                include_frame = EXCLUDED.include_frame,
                frame_text = EXCLUDED.frame_text
            RETURNING id, restaurant_id, label, table_number, fg_color, bg_color,
                      include_frame, frame_text, scan_count, created_at, updated_at;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.QuerySingleAsync<QrConfig>(
            new CommandDefinition(sql, config, cancellationToken: ct));
    }

    public async Task<long> IncrementScanBySlugAsync(string slug, CancellationToken ct = default)
    {
        const string sql = "SELECT public.fn_increment_qr_scan(@Slug);";
        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<long>(
            new CommandDefinition(sql, new { Slug = slug }, cancellationToken: ct));
    }
}
