using MiasoftNanus.PhoneBook.Application.Abstractions.CQRS;
using MiasoftNanus.PhoneBook.Domain.Abstractions;
using MiasoftNanus.PhoneBook.Domain.Abstractions.Pagination;
using MiasoftNanus.PhoneBook.Domain.Agendas.Entities;
using MiasoftNanus.PhoneBook.Domain.Agendas.Repositories;

namespace MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Queries.GetAgendaPaged;

/// <summary>
/// Retrieves one page of agendas from the repository. An empty page is a success, not an error.
/// </summary>
public sealed class GetAgendaPagedQueryHandler(IAgendaRepository agendaRepository) :
    IQueryHandler<GetAgendaPagedQuery, Result<PagedResult<Agenda>>>
{
    public async Task<Result<PagedResult<Agenda>>> HandleAsync(
        GetAgendaPagedQuery query,
        CancellationToken cancellationToken = default)
    {
        var agendas = await agendaRepository.GetPagedWithDetailsAsync(
            query.Criteria, query.PageRequest, cancellationToken);
        return Result.Success(agendas);
    }
}
