using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OzonWarehouse.Data;

namespace OzonWarehouse.Tests;

/// <summary>
/// Фабрика контекста на in-memory SQLite — данные не пишутся на диск.
/// </summary>
public static class TestDbHelper
{
    public static IDbContextFactory<WarehouseDbContext> CreateFactory()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<WarehouseDbContext>()
            .UseSqlite(connection)
            .Options;

        // Создаём схему один раз на этом соединении
        using (var ctx = new WarehouseDbContext(options))
            ctx.Database.EnsureCreated();

        return new TestDbContextFactory(options, connection);
    }

    private sealed class TestDbContextFactory : IDbContextFactory<WarehouseDbContext>
    {
        private readonly DbContextOptions<WarehouseDbContext> _options;
        // держим соединение открытым, иначе :memory: очистится
        private readonly SqliteConnection _connection;

        public TestDbContextFactory(DbContextOptions<WarehouseDbContext> options, SqliteConnection connection)
        {
            _options = options;
            _connection = connection;
        }

        public WarehouseDbContext CreateDbContext() => new(_options);
    }
}
