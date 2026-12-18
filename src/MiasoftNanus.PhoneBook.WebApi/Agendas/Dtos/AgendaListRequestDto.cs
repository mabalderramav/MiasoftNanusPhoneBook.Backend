using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;

namespace MiasoftNanus.PhoneBook.WebApi.Agendas.Dtos;

/// <summary>
/// Data transfer object with the query string of the agenda list. Every member is optional.
/// </summary>
public record AgendaListRequestDto(
    [property: FromQuery(Name = "page"), Description("Page number, starting at 1.")]
    int? Page,
    [property: FromQuery(Name = "pageSize"), Description("Records per page.")]
    int? PageSize,
    [property: FromQuery(Name = "search"), Description("Text to find, ignoring case.")]
    string? Search,
    [property: FromQuery(Name = "enabled"), Description("Only enabled (true) or disabled (false) agendas.")]
    bool? Enabled,
    [property: FromQuery(Name = "locationId"), Description("Only agendas of this location.")]
    Guid? LocationId,
    [property: FromQuery(Name = "sortBy"), Description("Field that orders the list.")]
    string? SortBy,
    [property: FromQuery(Name = "descending"), Description("Descending order when true.")]
    bool? Descending
);
