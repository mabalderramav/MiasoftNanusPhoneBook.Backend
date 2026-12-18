using MiasoftNanus.PhoneBook.Domain.Abstractions.Pagination;
using MiasoftNanus.PhoneBook.Domain.Agendas.Entities;
using MiasoftNanus.PhoneBook.Domain.Agendas.Queries;
using MiasoftNanus.PhoneBook.Domain.Agendas.Repositories;
using MiasoftNanus.PhoneBook.Infrastructure.Shared.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MiasoftNanus.PhoneBook.Infrastructure.Agendas;

/// <summary>
/// Represents a repository responsible for managing operations related to the Agenda entity,
/// such as creating, reading, updating, and deleting agenda records in the database.
/// </summary>
/// <remarks>
/// This class extends the functionality of the <see cref="CrudRepository{T}"/> base class,
/// providing a concrete implementation specifically for the <see cref="Agenda"/> entity, and
/// implements the <see cref="IAgendaRepository"/> interface to ensure adherence to the
/// domain-specific repository contract.
/// </remarks>
/// <param name="appDbContext">
/// The instance of <see cref="AppDbContext"/> utilized by the repository to interact with the database.
/// </param>
public class AgendaRepository(AppDbContext appDbContext) : CrudRepository<Agenda>(appDbContext), IAgendaRepository
{
    private const string LikeEscape = @"\";

    public async Task<Agenda?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await WithDetails().FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<ICollection<Agenda>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await WithDetails().ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<Agenda>> GetPagedWithDetailsAsync(
        AgendaListCriteria criteria,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        var agendas = ApplyFilters(WithDetails(), criteria);
        return await ApplySort(agendas, criteria).ToPagedResultAsync(pageRequest, cancellationToken);
    }

    public async Task LoadDetailsAsync(Agenda agenda, CancellationToken cancellationToken = default)
    {
        var entry = AppDbContext.Entry(agenda);
        // Skip references already loaded or fixed up from parents tracked by the handler.
        if (agenda.Workstation is null)
            await entry.Reference(a => a.Workstation).LoadAsync(cancellationToken);
        if (agenda.Location is null)
            await entry.Reference(a => a.Location).LoadAsync(cancellationToken);
        if (agenda.UserCreated is null)
            await entry.Reference(a => a.UserCreated).LoadAsync(cancellationToken);
    }

    private static IQueryable<Agenda> ApplyFilters(IQueryable<Agenda> agendas, AgendaListCriteria criteria)
    {
        if (criteria.Enabled is not null)
            agendas = agendas.Where(a => a.Enabled == criteria.Enabled);

        if (criteria.LocationId is not null)
            agendas = agendas.Where(a => a.LocationId == criteria.LocationId);

        if (criteria.Search is not null)
            agendas = ApplySearch(agendas, criteria.Search);

        return agendas;
    }

    private static IQueryable<Agenda> ApplySearch(IQueryable<Agenda> agendas, string search)
    {
        var pattern = $"%{EscapeLikePattern(search)}%";

        // Email and UserName have a value converter, so their .Value cannot be translated to SQL. The double cast
        // reads the text column directly.
        return agendas.Where(a =>
            EF.Functions.ILike(a.Code, pattern, LikeEscape)
            || EF.Functions.ILike(a.FullName, pattern, LikeEscape)
            || EF.Functions.ILike((string)(object)a.Email!, pattern, LikeEscape)
            || EF.Functions.ILike(a.DirectLine!, pattern, LikeEscape)
            || EF.Functions.ILike(a.Internal!, pattern, LikeEscape)
            || EF.Functions.ILike(a.Corporate!, pattern, LikeEscape)
            || EF.Functions.ILike(a.DirectAccess!, pattern, LikeEscape)
            || EF.Functions.ILike(a.Workstation!.Name, pattern, LikeEscape)
            || EF.Functions.ILike(a.Workstation!.Code, pattern, LikeEscape)
            || EF.Functions.ILike(a.Location!.Code, pattern, LikeEscape)
            || EF.Functions.ILike((string)(object)a.UserCreated!.UserName!, pattern, LikeEscape));
    }

    private static IOrderedQueryable<Agenda> ApplySort(IQueryable<Agenda> agendas, AgendaListCriteria criteria)
    {
        var descending = criteria.Descending;
        var sorted = criteria.SortBy switch
        {
            AgendaSortField.Code => agendas.OrderByDirection(a => a.Code, descending),
            AgendaSortField.DirectLine => agendas.OrderByDirection(a => a.DirectLine, descending),
            AgendaSortField.Internal => agendas.OrderByDirection(a => a.Internal, descending),
            AgendaSortField.Corporate => agendas.OrderByDirection(a => a.Corporate, descending),
            AgendaSortField.DirectAccess => agendas.OrderByDirection(a => a.DirectAccess, descending),
            AgendaSortField.Workstation => agendas.OrderByDirection(a => a.Workstation!.Name, descending),
            AgendaSortField.Location => agendas.OrderByDirection(a => a.Location!.Code, descending),
            AgendaSortField.Enabled => agendas.OrderByDirection(a => a.Enabled, descending),
            AgendaSortField.UserCreated => agendas.OrderByDirection(a => a.UserCreated!.UserName, descending),
            _ => agendas.OrderByDirection(a => a.FullName, descending)
        };

        // Records with the same value are listed by name. Id makes the order unique, so the pages are stable.
        return sorted.ThenBy(a => a.FullName).ThenBy(a => a.Id);
    }

    private static string EscapeLikePattern(string value)
    {
        return value
            .Replace(LikeEscape, LikeEscape + LikeEscape)
            .Replace("%", LikeEscape + "%")
            .Replace("_", LikeEscape + "_");
    }

    private IQueryable<Agenda> WithDetails()
    {
        return AppDbContext.Set<Agenda>()
            .AsNoTracking()
            .Include(a => a.Workstation)
            .Include(a => a.Location)
            .Include(a => a.UserCreated);
    }
}
