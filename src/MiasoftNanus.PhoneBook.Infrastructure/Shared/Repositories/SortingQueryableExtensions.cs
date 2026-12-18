using System.Linq.Expressions;

namespace MiasoftNanus.PhoneBook.Infrastructure.Shared.Repositories;

/// <summary>
/// Provides sorting for EF Core queries.
/// </summary>
public static class SortingQueryableExtensions
{
    /// <summary>
    /// Orders the query by a key, in the direction chosen by the client.
    /// </summary>
    /// <typeparam name="T">The type of the records.</typeparam>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <param name="source">The query to order.</param>
    /// <param name="keySelector">Selects the key.</param>
    /// <param name="descending">Whether the order is descending.</param>
    /// <returns>The ordered query.</returns>
    public static IOrderedQueryable<T> OrderByDirection<T, TKey>(
        this IQueryable<T> source,
        Expression<Func<T, TKey>> keySelector,
        bool descending)
    {
        return descending ? source.OrderByDescending(keySelector) : source.OrderBy(keySelector);
    }
}
