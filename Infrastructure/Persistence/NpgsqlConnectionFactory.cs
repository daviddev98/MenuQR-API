using Npgsql;

namespace MenuQr.Api.Infrastructure.Persistence;

public interface IDbConnectionFactory
{
    Task<NpgsqlConnection> OpenConnectionAsync(CancellationToken ct = default);
}

public sealed class NpgsqlConnectionFactory(NpgsqlDataSource dataSource) : IDbConnectionFactory
{
    public Task<NpgsqlConnection> OpenConnectionAsync(CancellationToken ct = default)
        => dataSource.OpenConnectionAsync(ct).AsTask();
}
