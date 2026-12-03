using Dapper;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;
using Npgsql;

namespace MenuQr.Api.Infrastructure.Persistence.Repositories;

public sealed class MenuItemRepository(IDbConnectionFactory db) : IMenuItemRepository
{
    public async Task<IReadOnlyList<MenuItem>> GetByRestaurantAsync(
        Guid restaurantId,
        bool onlyActiveCategories = false,
        CancellationToken ct = default)
    {
        const string itemsSql = """
            SELECT mi.id, mi.restaurant_id, mi.category_id, mi.name, mi.description,
                   mi.price, mi.image_url, mi.is_available, mi.is_featured,
                   mi.prep_time_minutes, mi.sort_order, mi.created_at, mi.updated_at
            FROM public.menu_items mi
            JOIN public.menu_categories mc
              ON mc.id = mi.category_id AND mc.restaurant_id = mi.restaurant_id
            WHERE mi.restaurant_id = @RestaurantId
              AND (@OnlyActiveCategories = FALSE OR mc.is_active = TRUE)
            ORDER BY mi.sort_order ASC, mi.created_at ASC;
            """;

        const string tagsSql = """
            SELECT mit.menu_item_id, dt.code
            FROM public.menu_item_tags mit
            JOIN public.dietary_tags dt ON dt.id = mit.tag_id
            JOIN public.menu_items mi ON mi.id = mit.menu_item_id
            WHERE mi.restaurant_id = @RestaurantId;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        var items = (await conn.QueryAsync<MenuItem>(
            new CommandDefinition(itemsSql, new { RestaurantId = restaurantId, OnlyActiveCategories = onlyActiveCategories }, cancellationToken: ct)))
            .AsList();

        if (items.Count == 0) return items;

        var tagRows = await conn.QueryAsync<(Guid MenuItemId, string Code)>(
            new CommandDefinition(tagsSql, new { RestaurantId = restaurantId }, cancellationToken: ct));

        var lookup = tagRows.ToLookup(r => r.MenuItemId, r => r.Code);
        foreach (var item in items)
        {
            item.TagCodes = lookup[item.Id].ToList();
        }

        return items;
    }

    public async Task<MenuItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        const string itemSql = """
            SELECT id, restaurant_id, category_id, name, description, price, image_url,
                   is_available, is_featured, prep_time_minutes, sort_order, created_at, updated_at
            FROM public.menu_items
            WHERE id = @Id;
            """;

        const string tagsSql = """
            SELECT dt.code
            FROM public.menu_item_tags mit
            JOIN public.dietary_tags dt ON dt.id = mit.tag_id
            WHERE mit.menu_item_id = @Id;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        var item = await conn.QuerySingleOrDefaultAsync<MenuItem>(
            new CommandDefinition(itemSql, new { Id = id }, cancellationToken: ct));
        if (item is null) return null;

        var tags = await conn.QueryAsync<string>(
            new CommandDefinition(tagsSql, new { Id = id }, cancellationToken: ct));
        item.TagCodes = tags.AsList();
        return item;
    }

    public async Task<MenuItem> CreateAsync(MenuItem item, CancellationToken ct = default)
    {
        const string insertSql = """
            INSERT INTO public.menu_items (
                restaurant_id, category_id, name, description, price, image_url,
                is_available, is_featured, prep_time_minutes, sort_order
            )
            VALUES (
                @RestaurantId,
                @CategoryId,
                @Name,
                @Description,
                @Price,
                @ImageUrl,
                @IsAvailable,
                @IsFeatured,
                @PrepTimeMinutes,
                (SELECT COALESCE(MAX(sort_order), 0) + 1 FROM public.menu_items WHERE category_id = @CategoryId)
            )
            RETURNING id, restaurant_id, category_id, name, description, price, image_url,
                      is_available, is_featured, prep_time_minutes, sort_order, created_at, updated_at;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);

        var created = await conn.QuerySingleAsync<MenuItem>(
            new CommandDefinition(insertSql, item, tx, cancellationToken: ct));

        created.TagCodes = await ReplaceTagsAsync(conn, tx, created.Id, item.TagCodes, ct);

        await tx.CommitAsync(ct);
        return created;
    }

    public async Task<MenuItem?> UpdateAsync(MenuItem item, CancellationToken ct = default)
    {
        const string updateSql = """
            UPDATE public.menu_items
            SET category_id = @CategoryId,
                name = @Name,
                description = @Description,
                price = @Price,
                image_url = @ImageUrl,
                is_available = @IsAvailable,
                is_featured = @IsFeatured,
                prep_time_minutes = @PrepTimeMinutes
            WHERE id = @Id AND restaurant_id = @RestaurantId
            RETURNING id, restaurant_id, category_id, name, description, price, image_url,
                      is_available, is_featured, prep_time_minutes, sort_order, created_at, updated_at;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);

        var updated = await conn.QuerySingleOrDefaultAsync<MenuItem>(
            new CommandDefinition(updateSql, item, tx, cancellationToken: ct));
        if (updated is null) return null;

        updated.TagCodes = await ReplaceTagsAsync(conn, tx, updated.Id, item.TagCodes, ct);

        await tx.CommitAsync(ct);
        return updated;
    }

    public async Task<bool> DeleteAsync(Guid id, Guid restaurantId, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.menu_items WHERE id = @Id AND restaurant_id = @RestaurantId;";
        await using var conn = await db.OpenConnectionAsync(ct);
        var affected = await conn.ExecuteAsync(
            new CommandDefinition(sql, new { Id = id, RestaurantId = restaurantId }, cancellationToken: ct));
        return affected > 0;
    }

    public async Task<IReadOnlyList<DietaryTag>> GetAllDietaryTagsAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT id, code, label, color FROM public.dietary_tags ORDER BY id ASC;";
        await using var conn = await db.OpenConnectionAsync(ct);
        var rows = await conn.QueryAsync<DietaryTag>(new CommandDefinition(sql, cancellationToken: ct));
        return rows.AsList();
    }

    private static async Task<List<string>> ReplaceTagsAsync(
        NpgsqlConnection conn,
        NpgsqlTransaction tx,
        Guid menuItemId,
        List<string> tagCodes,
        CancellationToken ct)
    {
        const string deleteSql = "DELETE FROM public.menu_item_tags WHERE menu_item_id = @MenuItemId;";
        await conn.ExecuteAsync(new CommandDefinition(deleteSql, new { MenuItemId = menuItemId }, tx, cancellationToken: ct));

        var distinctCodes = tagCodes
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim().ToLowerInvariant())
            .Distinct()
            .ToArray();

        if (distinctCodes.Length == 0) return [];

        const string insertTagsSql = """
            INSERT INTO public.menu_item_tags (menu_item_id, tag_id)
            SELECT @MenuItemId, dt.id
            FROM public.dietary_tags dt
            WHERE dt.code = ANY(@Codes)
            ON CONFLICT DO NOTHING;
            """;

        await conn.ExecuteAsync(new CommandDefinition(
            insertTagsSql,
            new { MenuItemId = menuItemId, Codes = distinctCodes },
            tx,
            cancellationToken: ct));

        const string readBackSql = """
            SELECT dt.code
            FROM public.menu_item_tags mit
            JOIN public.dietary_tags dt ON dt.id = mit.tag_id
            WHERE mit.menu_item_id = @MenuItemId;
            """;

        return (await conn.QueryAsync<string>(
            new CommandDefinition(readBackSql, new { MenuItemId = menuItemId }, tx, cancellationToken: ct))).AsList();
    }
}
