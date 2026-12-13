using MMr.MoneyManager20.Data.Abstractions;

namespace MMr.MoneyManager20.Business;

/// <summary>Business rules for categories. Knows the repository interface only, not SQLite.</summary>
public sealed class CategoryService
{
    public const int MaxNameLength = 50;

    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(cancellationToken);

    /// <summary>
    /// Creates a category. The name is trimmed, must not be empty, must not exceed
    /// <see cref="MaxNameLength"/> characters and must be unique (case-insensitive).
    /// </summary>
    public async Task<Category> CreateCategoryAsync(string name, CancellationToken cancellationToken = default)
    {
        var trimmed = name?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
            throw new ArgumentException("Category name is required.", nameof(name));
        if (trimmed.Length > MaxNameLength)
            throw new ArgumentException($"Category name must be {MaxNameLength} characters or fewer.", nameof(name));

        if (await _repository.FindByNameAsync(trimmed, cancellationToken) is not null)
            throw new InvalidOperationException($"Category '{trimmed}' already exists.");

        return await _repository.AddAsync(trimmed, cancellationToken);
    }
}
