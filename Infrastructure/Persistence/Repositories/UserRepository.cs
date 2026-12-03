using Dapper;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;

namespace MenuQr.Api.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(IDbConnectionFactory db) : IUserRepository
{
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, full_name, email, password_hash, avatar_url, is_active, created_at, updated_at
            FROM public.users
            WHERE id = @Id;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<User>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, full_name, email, password_hash, avatar_url, is_active, created_at, updated_at
            FROM public.users
            WHERE lower(email) = lower(@Email);
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<User>(
            new CommandDefinition(sql, new { Email = email.Trim() }, cancellationToken: ct));
    }

    public async Task<User> CreateAsync(User user, CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO public.users (full_name, email, password_hash, avatar_url)
            VALUES (@FullName, lower(@Email), @PasswordHash, @AvatarUrl)
            RETURNING id, full_name, email, password_hash, avatar_url, is_active, created_at, updated_at;
            """;

        await using var conn = await db.OpenConnectionAsync(ct);
        return await conn.QuerySingleAsync<User>(
            new CommandDefinition(sql, user, cancellationToken: ct));
    }
}
