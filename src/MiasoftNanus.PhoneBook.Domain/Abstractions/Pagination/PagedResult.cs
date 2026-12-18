namespace MiasoftNanus.PhoneBook.Domain.Abstractions.Pagination;

/// <summary>
/// Represents one page of a collection together with the metadata needed to navigate it.
/// </summary>
/// <typeparam name="T">The type of the records.</typeparam>
/// <param name="Items">The records of the page.</param>
/// <param name="Page">The 1-based page number.</param>
/// <param name="PageSize">The maximum number of records per page.</param>
/// <param name="TotalRecords">The number of records in the whole collection.</param>
public sealed record PagedResult<T>(IReadOnlyCollection<T> Items, int Page, int PageSize, int TotalRecords)
{
    /// <summary>
    /// Gets the number of pages, rounded up because a partial page is still a page: 28 records with a page
    /// size of 5 are 6 pages.
    /// </summary>
    public int TotalPages => (int)Math.Ceiling(TotalRecords / (double)PageSize);
}
