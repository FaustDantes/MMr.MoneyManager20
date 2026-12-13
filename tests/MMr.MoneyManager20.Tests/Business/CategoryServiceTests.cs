using MMr.MoneyManager20.Business;
using MMr.MoneyManager20.Data.Abstractions;

namespace MMr.MoneyManager20.Tests.Business;

public class CategoryServiceTests
{
    [Fact]
    public async Task CreateCategoryAsync_TrimsNameAndStoresIt()
    {
        var repository = new InMemoryCategoryRepository();
        var service = new CategoryService(repository);

        var created = await service.CreateCategoryAsync("  Groceries  ");

        Assert.Equal("Groceries", created.Name);
        Assert.Single(await repository.GetAllAsync());
    }

    /// <summary>Hand-written fake: the service test needs no database.</summary>
    private sealed class InMemoryCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _items = [];

        public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<Category>>(_items.ToList());

        public Task<Category?> FindByNameAsync(string name, CancellationToken cancellationToken = default)
            => Task.FromResult(_items.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)));

        public Task<Category> AddAsync(string name, CancellationToken cancellationToken = default)
        {
            var category = new Category(_items.Count + 1, name);
            _items.Add(category);
            return Task.FromResult(category);
        }
    }
}
