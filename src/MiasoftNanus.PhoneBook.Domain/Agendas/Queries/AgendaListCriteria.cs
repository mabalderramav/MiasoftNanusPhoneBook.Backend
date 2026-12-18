using MiasoftNanus.PhoneBook.Domain.Abstractions;
using MiasoftNanus.PhoneBook.Domain.Agendas.Errors;

namespace MiasoftNanus.PhoneBook.Domain.Agendas.Queries;

/// <summary>
/// Represents the search, filters and order of a list of agendas. A <c>null</c> search or filter is not applied.
/// </summary>
public sealed record AgendaListCriteria
{
    // Only exact names are accepted. Enum.TryParse would also accept numbers such as "3".
    private static readonly Dictionary<string, AgendaSortField> SortFields = Enum.GetValues<AgendaSortField>()
        .ToDictionary(field => field.ToString(), StringComparer.OrdinalIgnoreCase);

    private AgendaListCriteria()
    {
    }

    /// <summary>Gets the trimmed text to search for, or <c>null</c> to not search.</summary>
    public string? Search { get; private init; }

    /// <summary>Gets the enabled state to filter by, or <c>null</c> for both states.</summary>
    public bool? Enabled { get; private init; }

    /// <summary>Gets the location to filter by, or <c>null</c> for every location.</summary>
    public Guid? LocationId { get; private init; }

    /// <summary>Gets the field that orders the list.</summary>
    public AgendaSortField SortBy { get; private init; }

    /// <summary>Gets whether the order is descending.</summary>
    public bool Descending { get; private init; }

    /// <summary>
    /// Creates the criteria from the values sent by the client.
    /// </summary>
    /// <param name="search">The text to search for. A blank text is the same as none.</param>
    /// <param name="enabled">The enabled state to filter by.</param>
    /// <param name="locationId">The identifier of the location to filter by.</param>
    /// <param name="sortBy">The name of an <see cref="AgendaSortField"/>, ignoring case. A blank name means
    /// <see cref="AgendaSortField.FullName"/>.</param>
    /// <param name="descending">Whether the order is descending. The default is ascending.</param>
    /// <returns>The criteria, or <see cref="AgendaErrors.InvalidSortField"/> if the name is unknown.</returns>
    public static Result<AgendaListCriteria> Create(
        string? search,
        bool? enabled,
        Guid? locationId,
        string? sortBy,
        bool? descending)
    {
        var sortField = AgendaSortField.FullName;
        if (!string.IsNullOrWhiteSpace(sortBy) && !SortFields.TryGetValue(sortBy.Trim(), out sortField))
            return Result.Failure<AgendaListCriteria>(AgendaErrors.InvalidSortField);

        return Result.Success(new AgendaListCriteria
        {
            Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
            Enabled = enabled,
            LocationId = locationId,
            SortBy = sortField,
            Descending = descending ?? false
        });
    }
}
