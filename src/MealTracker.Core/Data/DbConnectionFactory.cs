using Microsoft.Data.Sqlite;
using System;
using System.Threading.Tasks;

namespace MealTracker.Core.Data;

public interface IDbConnectionFactory
{
    Task<T> ExecuteAsync<T>(Func<SqliteConnection, Task<T>> operation);
    Task ExecuteAsync(Func<SqliteConnection, Task> operation);
}

public class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<T> ExecuteAsync<T>(Func<SqliteConnection, Task<T>> operation)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await EnableForeignKeysAsync(connection);
        return await operation(connection);
    }

    public async Task ExecuteAsync(Func<SqliteConnection, Task> operation)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await EnableForeignKeysAsync(connection);
        await operation(connection);
    }

    private static async Task EnableForeignKeysAsync(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;";
        await command.ExecuteNonQueryAsync();
    }
}
