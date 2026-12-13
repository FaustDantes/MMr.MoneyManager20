namespace MMr.MoneyManager20.Data.Abstractions;

/// <summary>Storage contract for categories. The business layer depends only on this interface.</summary>
public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Category?> FindByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>Inserts a category and returns it with the generated Id.</summary>
    Task<Category> AddAsync(string name, CancellationToken cancellationToken = default);
}
