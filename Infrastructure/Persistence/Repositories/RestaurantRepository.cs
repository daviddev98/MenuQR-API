using Dapper;
using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;

namespace MenuQr.Api.Infrastructure.Persistence.Repositories;

public sealed class RestaurantRepository(IDbConnectionFactory db) : IRestaurantRepository
{
    private const string SelectColumns = """
        id, owner_id, name, slug, description, cuisine_type, logo_url, cover_url,
        primary_color, currency_code, currency_symbol, phone, whatsapp, address,
        opening_hours, is_active, created_at, updated_at
        """;

    public async Task<IReadOnlyList<Restaurant>> GetByOwnerAsync(Guid ownerId, CancellationToken ct = default)
    {
        var sql = $"""
            SELECT {SelectColumns}
            FROM public.restaurants
            WHERE owner_id = @OwnerId
            ORDER BY created_at ASC;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        var rows = await conn.QueryAsync<Restaurant>(
            new CommandDefinition(sql, new { OwnerId = ownerId }, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<RestaurantSummaryResponse>> GetSummariesByOwnerAsync(Guid ownerId, CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, name, slug, is_active,
                   total_categories::int AS total_categories,
                   total_items::int AS total_items,
                   available_items::int AS available_items,
                   scan_count
            FROM public.vw_restaurant_summary
            WHERE owner_id = @OwnerId
            ORDER BY name ASC;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        var rows = await conn.QueryAsync<RestaurantSummaryResponse>(
            new CommandDefinition(sql, new { OwnerId = ownerId }, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<Restaurant?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var sql = $"SELECT {SelectColumns} FROM public.restaurants WHERE id = @Id;";
        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<Restaurant>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public async Task<Restaurant?> GetBySlugAsync(string slug, CancellationToken ct = default)
    {
        var sql = $"SELECT {SelectColumns} FROM public.restaurants WHERE slug = @Slug;";
        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<Restaurant>(
            new CommandDefinition(sql, new { Slug = slug }, cancellationToken: ct));
    }

    public async Task<bool> SlugExistsAsync(string slug, Guid? excludeRestaurantId = null, CancellationToken ct = default)
    {
        const string sql = """
            SELECT EXISTS(
                SELECT 1 FROM public.restaurants
                WHERE slug = @Slug
                  AND (@ExcludeId IS NULL OR id <> @ExcludeId)
            );
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { Slug = slug, ExcludeId = excludeRestaurantId }, cancellationToken: ct));
    }

    public async Task<Restaurant> CreateWithDefaultsAsync(Restaurant restaurant, CancellationToken ct = default)
    {
        var insertRestaurantSql = $"""
            INSERT INTO public.restaurants (
                owner_id, name, slug, description, cuisine_type, logo_url, cover_url,
                primary_color, currency_code, currency_symbol, phone, whatsapp, address, opening_hours, is_active
            )
            VALUES (
                @OwnerId, @Name, @Slug, @Description, @CuisineType, @LogoUrl, @CoverUrl,
                @PrimaryColor, @CurrencyCode, @CurrencySymbol, @Phone, @Whatsapp, @Address, @OpeningHours, @IsActive
            )
            RETURNING {SelectColumns};
            """;

        const string insertDefaultCategorySql = """
            INSERT INTO public.menu_categories (restaurant_id, name, description, sort_order, is_active)
            VALUES (@RestaurantId, 'Platos Principales', '', 1, TRUE);
            """;

        const string insertDefaultQrSql = """
            INSERT INTO public.qr_configs (restaurant_id, label, fg_color, bg_color, include_frame, frame_text)
            VALUES (@RestaurantId, 'Menú Principal', '#1C1917', '#FFFFFF', TRUE, @FrameText);
            """;

        // Crea restaurante, categoria base y configuracion QR en una sola transaccion atomica
        await using var conn = await db.OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);

        var created = await conn.QuerySingleAsync<Restaurant>(
            new CommandDefinition(insertRestaurantSql, restaurant, tx, cancellationToken: ct));

        await conn.ExecuteAsync(new CommandDefinition(
            insertDefaultCategorySql,
            new { RestaurantId = created.Id },
            tx,
            cancellationToken: ct));

        await conn.ExecuteAsync(new CommandDefinition(
            insertDefaultQrSql,
            new { RestaurantId = created.Id, FrameText = $"Escanea para ver el menú de {created.Name}" },
            tx,
            cancellationToken: ct));

        await tx.CommitAsync(ct);
        return created;
    }

    public async Task<Restaurant?> UpdateAsync(Restaurant restaurant, CancellationToken ct = default)
    {
        var sql = $"""
            UPDATE public.restaurants
            SET name = @Name,
                slug = @Slug,
                description = @Description,
                cuisine_type = @CuisineType,
                logo_url = @LogoUrl,
                cover_url = @CoverUrl,
                primary_color = @PrimaryColor,
                currency_code = @CurrencyCode,
                currency_symbol = @CurrencySymbol,
                phone = @Phone,
                whatsapp = @Whatsapp,
                address = @Address,
                opening_hours = @OpeningHours,
                is_active = @IsActive
            WHERE id = @Id AND owner_id = @OwnerId
            RETURNING {SelectColumns};
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<Restaurant>(
            new CommandDefinition(sql, restaurant, cancellationToken: ct));
    }

    public async Task<bool> DeleteAsync(Guid id, Guid ownerId, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.restaurants WHERE id = @Id AND owner_id = @OwnerId;";
        await using var conn = await db.OpenConnectionAsync(ct);
        var affected = await conn.ExecuteAsync(
            new CommandDefinition(sql, new { Id = id, OwnerId = ownerId }, cancellationToken: ct));
        return affected > 0;
    }
}
