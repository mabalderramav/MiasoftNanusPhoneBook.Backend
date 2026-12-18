using MiasoftNanus.PhoneBook.Domain.Abstractions.Pagination;
using MiasoftNanus.PhoneBook.WebApi.Shared.Dtos;

namespace MiasoftNanus.PhoneBook.WebApi.Shared.Mappers;

/// <summary>
/// Provides mapping between paged results and DTOs.
/// </summary>
public static class PagedResultMap
{
    /// <summary>
    /// Maps a paged result to its response DTO.
    /// </summary>
    /// <typeparam name="TSource">The type of the records in the paged result.</typeparam>
    /// <typeparam name="TDto">The type of the records in the response.</typeparam>
    /// <param name="pagedResult">The paged result to map.</param>
    /// <param name="toDto">Maps a single record.</param>
    /// <returns>The response DTO.</returns>
    public static PagedResponseDto<TDto> ToPagedDto<TSource, TDto>(
        this PagedResult<TSource> pagedResult,
        Func<TSource, TDto> toDto)
    {
        return new PagedResponseDto<TDto>(
            pagedResult.Items.Select(toDto).ToList(),
            pagedResult.Page,
            pagedResult.PageSize,
            pagedResult.TotalRecords,
            pagedResult.TotalPages);
    }
}
