using MiasoftNanus.PhoneBook.Application.Abstractions.CQRS;
using MiasoftNanus.PhoneBook.Domain.Abstractions;
using MiasoftNanus.PhoneBook.Domain.Abstractions.Pagination;
using MiasoftNanus.PhoneBook.Domain.Agendas.Entities;
using MiasoftNanus.PhoneBook.Domain.Agendas.Queries;

namespace MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Queries.GetAgendaPaged;

/// <summary>
/// Represents a query to retrieve one page of the agendas that match the criteria.
/// </summary>
/// <param name="Criteria">The search, filters and order to apply.</param>
/// <param name="PageRequest">The page to retrieve.</param>
public record GetAgendaPagedQuery(AgendaListCriteria Criteria, PageRequest PageRequest) :
    IQuery<Result<PagedResult<Agenda>>>;
