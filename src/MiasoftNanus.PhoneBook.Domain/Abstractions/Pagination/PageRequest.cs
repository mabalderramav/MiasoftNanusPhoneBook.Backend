namespace MiasoftNanus.PhoneBook.Domain.Abstractions.Pagination;

/// <summary>
/// Represents a request for one page of a collection. The values are always valid: <see cref="Create"/>
/// normalizes whatever the client sent.
/// </summary>
public sealed record PageRequest
{
    /// <summary>The page used when the client sends none, or one lower than 1.</summary>
    public const int DefaultPage = 1;

    /// <summary>The page size used when the client sends none, or one lower than 1.</summary>
    public const int DefaultPageSize = 10;

    /// <summary>The largest page size allowed. Higher values are reduced to it.</summary>
    public const int MaxPageSize = 100;

    private PageRequest(int page, int pageSize)
    {
        Page = page;
        PageSize = pageSize;
    }

    /// <summary>Gets the 1-based page number.</summary>
    public int Page { get; }

    /// <summary>Gets the number of records per page.</summary>
    public int PageSize { get; }

    /// <summary>Gets the number of records before this page: page 1 skips 0, page 2 skips one page size...</summary>
    /// <remarks>
    /// Computed as <see cref="long"/> and capped, because a very high page would overflow <see cref="int"/>
    /// and produce a negative OFFSET, which PostgreSQL rejects.
    /// </remarks>
    public int Skip => (int)Math.Min((Page - 1L) * PageSize, int.MaxValue);

    /// <summary>
    /// Creates a page request, replacing missing or out-of-range values with valid ones.
    /// </summary>
    /// <param name="page">The requested 1-based page number.</param>
    /// <param name="pageSize">The requested number of records per page.</param>
    /// <returns>A page request with a page of at least 1 and a page size between 1 and
    /// <see cref="MaxPageSize"/>.</returns>
    public static PageRequest Create(int? page, int? pageSize)
    {
        var normalizedPage = page is null or < 1 ? DefaultPage : page.Value;
        var normalizedPageSize = pageSize is null or < 1 ? DefaultPageSize : Math.Min(pageSize.Value, MaxPageSize);
        return new PageRequest(normalizedPage, normalizedPageSize);
    }
}
