namespace MMr.MoneyManager20.Data.Abstractions;

/// <summary>A spending or income category, for example "Groceries".</summary>
public sealed record Category(long Id, string Name);
