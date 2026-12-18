namespace MiasoftNanus.PhoneBook.WebApi.Shared.Dtos;

/// <summary>
/// Data transfer object representing one page of records and the metadata a client needs to navigate the pages.
/// </summary>
/// <typeparam name="T">The type of the records.</typeparam>
/// <param name="Data">The records of the page.</param>
/// <param name="Page">The 1-based page number.</param>
/// <param name="PageSize">The maximum number of records per page.</param>
/// <param name="TotalRecords">The number of records in the whole collection.</param>
/// <param name="TotalPages">The number of pages.</param>
public record PagedResponseDto<T>(
    IReadOnlyCollection<T> Data,
    int Page,
    int PageSize,
    int TotalRecords,
    int TotalPages
);
