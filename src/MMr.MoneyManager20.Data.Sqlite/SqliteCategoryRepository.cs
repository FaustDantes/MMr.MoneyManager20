using Microsoft.Data.Sqlite;
using MMr.MoneyManager20.Data.Abstractions;

namespace MMr.MoneyManager20.Data.Sqlite;

/// <summary>SQLite implementation of <see cref="ICategoryRepository"/> with plain ADO.NET (Microsoft.Data.Sqlite).</summary>
public sealed class SqliteCategoryRepository : ICategoryRepository
{
    private readonly string _connectionString;

    public SqliteCategoryRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    /// <summary>Creates the schema if it does not exist. Call once at startup.</summary>
    public async Task EnsureCreatedAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Category (
                Id   INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT    NOT NULL UNIQUE COLLATE NOCASE
            );
            """;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name FROM Category ORDER BY Name;";

        var result = new List<Category>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new Category(reader.GetInt64(0), reader.GetString(1)));
        }
        return result;
    }

    public async Task<Category?> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name FROM Category WHERE Name = $name;";
        command.Parameters.AddWithValue("$name", name);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? new Category(reader.GetInt64(0), reader.GetString(1))
            : null;
    }

    public async Task<Category> AddAsync(string name, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        // Parameterized query: never concatenate user input into SQL.
        command.CommandText = "INSERT INTO Category (Name) VALUES ($name) RETURNING Id;";
        command.Parameters.AddWithValue("$name", name);

        var id = (long)(await command.ExecuteScalarAsync(cancellationToken))!;
        return new Category(id, name);
    }

    private async Task<SqliteConnection> OpenAsync(CancellationToken cancellationToken)
    {
        var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
