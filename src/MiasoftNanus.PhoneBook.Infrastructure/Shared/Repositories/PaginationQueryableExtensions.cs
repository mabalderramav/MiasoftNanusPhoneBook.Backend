using MiasoftNanus.PhoneBook.Domain.Abstractions.Pagination;
using Microsoft.EntityFrameworkCore;

namespace MiasoftNanus.PhoneBook.Infrastructure.Shared.Repositories;

/// <summary>
/// Provides pagination for EF Core queries.
/// </summary>
public static class PaginationQueryableExtensions
{
    /// <summary>
    /// Executes the query for a single page and counts all the records of the query.
    /// </summary>
    /// <remarks>
    /// Runs two database queries: a COUNT, and the page itself. The source must be ordered by a unique key.
    /// Without a stable order the database may return rows in a different order on each call, so a record could
    /// appear on two pages or on none.
    /// </remarks>
    /// <typeparam name="T">The type of the records.</typeparam>
    /// <param name="source">The ordered query to paginate.</param>
    /// <param name="pageRequest">The page to retrieve.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>The requested page and its metadata.</returns>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IOrderedQueryable<T> source,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        var totalRecords = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip(pageRequest.Skip)
            .Take(pageRequest.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<T>(items, pageRequest.Page, pageRequest.PageSize, totalRecords);
    }
}
