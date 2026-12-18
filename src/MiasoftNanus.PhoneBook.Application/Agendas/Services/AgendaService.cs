using MiasoftNanus.PhoneBook.Application.Abstractions.CQRS;
using MiasoftNanus.PhoneBook.Application.Abstractions.Services;
using MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Commands.CreateAgenda;
using MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Commands.DeleteAgenda;
using MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Commands.DeletePhotoAgenda;
using MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Commands.PatchAgenda;
using MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Commands.UpdateAgenda;
using MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Commands.UploadPhotoAgenda;
using MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Queries.GetAgendaAll;
using MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Queries.GetAgendaById;
using MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Queries.GetAgendaPaged;
using MiasoftNanus.PhoneBook.Application.Agendas.UseCases.Queries.GetPhotoAgenda;
using MiasoftNanus.PhoneBook.Domain.Abstractions;
using MiasoftNanus.PhoneBook.Domain.Abstractions.Pagination;
using MiasoftNanus.PhoneBook.Domain.Agendas.Entities;
using MiasoftNanus.PhoneBook.Domain.Agendas.Queries;
using MiasoftNanus.PhoneBook.Domain.Agendas.Services;

namespace MiasoftNanus.PhoneBook.Application.Agendas.Services;

/// <summary>
/// Provides CRUD functionality for agendas through the CQRS dispatcher.
/// </summary>
public class AgendaService(IDispatcher dispatcher)
    : CrudCqrsService<Agenda, Guid>(dispatcher), IAgendaService
{
    protected override ICommand<Result<Agenda>> BuildCreateCommand(Agenda entity)
    {
        return new CreateAgendaCommand(
            entity.Code,
            entity.FullName,
            entity.Email!.Value,
            entity.Enabled,
            entity.ImagePath,
            entity.DirectLine,
            entity.Internal,
            entity.Corporate,
            entity.DirectAccess,
            entity.WorkstationId,
            entity.LocationId,
            entity.UserIdCreated);
    }

    protected override IQuery<Result<Agenda>> BuildGetByIdQuery(Guid id)
    {
        return new GetAgendaByIdQuery(id);
    }

    protected override IQuery<Result<ICollection<Agenda>>> BuildGetAllQuery()
    {
        return new GetAgendaAllQuery();
    }

    protected override ICommand<Result<Agenda>> BuildUpdateCommand(Guid id, Agenda entity)
    {
        return new UpdateAgendaCommand(
            id,
            entity.Code,
            entity.FullName,
            entity.Email!.Value,
            entity.Enabled,
            entity.ImagePath,
            entity.DirectLine,
            entity.Internal,
            entity.Corporate,
            entity.DirectAccess,
            entity.WorkstationId,
            entity.LocationId,
            entity.UserIdCreated);
    }

    protected override ICommand<Result> BuildDeleteCommand(Guid id)
    {
        return new DeleteAgendaCommand(id);
    }

    public Task<Result<PagedResult<Agenda>>> GetPagedAsync(
        AgendaListCriteria criteria,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        return Dispatcher.SendQueryAsync(new GetAgendaPagedQuery(criteria, pageRequest), cancellationToken);
    }

    public Task<Result<Agenda>> PatchAsync(Guid id, AgendaPatchData data, CancellationToken cancellationToken = default)
    {
        return Dispatcher.SendCommandAsync(new PatchAgendaCommand(id, data), cancellationToken);
    }

    public Task<Result<Agenda>> UploadPhotoAsync(
        Guid id,
        Stream content,
        string fileName,
        long length,
        CancellationToken cancellationToken = default)
    {
        return Dispatcher.SendCommandAsync(
            new UploadPhotoAgendaCommand(id, content, fileName, length), cancellationToken);
    }

    public Task<Result<AgendaPhoto>> GetPhotoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Dispatcher.SendQueryAsync(new GetPhotoAgendaQuery(id), cancellationToken);
    }

    public Task<Result> DeletePhotoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Dispatcher.SendCommandAsync(new DeletePhotoAgendaCommand(id), cancellationToken);
    }
}
