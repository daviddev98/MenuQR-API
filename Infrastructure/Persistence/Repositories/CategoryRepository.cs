using Dapper;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;

namespace MenuQr.Api.Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository(IDbConnectionFactory db) : ICategoryRepository
{
    public async Task<IReadOnlyList<MenuCategory>> GetByRestaurantAsync(
        Guid restaurantId,
        bool onlyActive = false,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, restaurant_id, name, description, sort_order, is_active, created_at, updated_at
            FROM public.menu_categories
            WHERE restaurant_id = @RestaurantId
              AND (@OnlyActive = FALSE OR is_active = TRUE)
            ORDER BY sort_order ASC, created_at ASC;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        var rows = await conn.QueryAsync<MenuCategory>(
            new CommandDefinition(sql, new { RestaurantId = restaurantId, OnlyActive = onlyActive }, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<MenuCategory?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, restaurant_id, name, description, sort_order, is_active, created_at, updated_at
            FROM public.menu_categories
            WHERE id = @Id;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<MenuCategory>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public async Task<MenuCategory> CreateAsync(MenuCategory category, CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO public.menu_categories (restaurant_id, name, description, sort_order, is_active)
            VALUES (
                @RestaurantId,
                @Name,
                @Description,
                (SELECT COALESCE(MAX(sort_order), 0) + 1 FROM public.menu_categories WHERE restaurant_id = @RestaurantId),
                @IsActive
            )
            RETURNING id, restaurant_id, name, description, sort_order, is_active, created_at, updated_at;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.QuerySingleAsync<MenuCategory>(
            new CommandDefinition(sql, category, cancellationToken: ct));
    }

    public async Task<MenuCategory?> UpdateAsync(MenuCategory category, CancellationToken ct = default)
    {
        const string sql = """
            UPDATE public.menu_categories
            SET name = @Name,
                description = @Description,
                is_active = @IsActive
            WHERE id = @Id AND restaurant_id = @RestaurantId
            RETURNING id, restaurant_id, name, description, sort_order, is_active, created_at, updated_at;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<MenuCategory>(
            new CommandDefinition(sql, category, cancellationToken: ct));
    }

    public async Task<bool> DeleteAsync(Guid id, Guid restaurantId, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.menu_categories WHERE id = @Id AND restaurant_id = @RestaurantId;";
        await using var conn = await db.OpenConnectionAsync(ct);
        var affected = await conn.ExecuteAsync(
            new CommandDefinition(sql, new { Id = id, RestaurantId = restaurantId }, cancellationToken: ct));
        return affected > 0;
    }

    public async Task<bool> ReorderAsync(Guid restaurantId, Guid categoryId, string direction, CancellationToken ct = default)
    {
        const string selectSql = """
            SELECT id, sort_order
            FROM public.menu_categories
            WHERE restaurant_id = @RestaurantId
            ORDER BY sort_order ASC, created_at ASC
            FOR UPDATE;
            """;

        const string updateOrderSql = """
            UPDATE public.menu_categories
            SET sort_order = @SortOrder
            WHERE id = @Id;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);

        var list = (await conn.QueryAsync<(Guid Id, int SortOrder)>(
            new CommandDefinition(selectSql, new { RestaurantId = restaurantId }, tx, cancellationToken: ct))).AsList();

        var idx = list.FindIndex(c => c.Id == categoryId);
        if (idx < 0) return false;

        var swapIdx = direction == "up" ? idx - 1 : idx + 1;
        if (swapIdx < 0 || swapIdx >= list.Count) return false;

        (list[idx], list[swapIdx]) = (list[swapIdx], list[idx]);

        for (var i = 0; i < list.Count; i++)
        {
            await conn.ExecuteAsync(new CommandDefinition(
                updateOrderSql,
                new { Id = list[i].Id, SortOrder = i + 1 },
                tx,
                cancellationToken: ct));
        }

        await tx.CommitAsync(ct);
        return true;
    }
}
