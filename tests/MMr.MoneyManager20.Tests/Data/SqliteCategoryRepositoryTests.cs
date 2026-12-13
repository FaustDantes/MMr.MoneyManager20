using Microsoft.Data.Sqlite;
using MMr.MoneyManager20.Data.Sqlite;

namespace MMr.MoneyManager20.Tests.Data;

public sealed class SqliteCategoryRepositoryTests : IDisposable
{
    // A named in-memory database lives while at least one connection is open.
    // _keepAlive holds it open because the repository opens and closes its own connections.
    private readonly string _connectionString = $"Data Source=test-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
    private readonly SqliteConnection _keepAlive;

    public SqliteCategoryRepositoryTests()
    {
        _keepAlive = new SqliteConnection(_connectionString);
        _keepAlive.Open();
    }

    [Fact]
    public async Task AddAsync_ThenGetAllAsync_ReturnsStoredCategory()
    {
        var repository = new SqliteCategoryRepository(_connectionString);
        await repository.EnsureCreatedAsync();

        var added = await repository.AddAsync("Rent");
        var all = await repository.GetAllAsync();

        var stored = Assert.Single(all);
        Assert.Equal(added, stored);
        Assert.True(stored.Id > 0);
    }

    public void Dispose() => _keepAlive.Dispose();
}
