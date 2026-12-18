using MiasoftNanus.PhoneBook.Application.Abstractions.CQRS;
using MiasoftNanus.PhoneBook.Domain.Abstractions;
using MiasoftNanus.PhoneBook.Domain.Abstractions.Pagination;
using MiasoftNanus.PhoneBook.Domain.Agendas.Entities;

namespace MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Queries.GetAgendaPaged;

/// <summary>
/// Represents a query to retrieve one page of agendas.
/// </summary>
/// <param name="PageRequest">The page to retrieve.</param>
public record GetAgendaPagedQuery(PageRequest PageRequest) : IQuery<Result<PagedResult<Agenda>>>;
