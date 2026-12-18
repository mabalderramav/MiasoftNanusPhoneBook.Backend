using MiasoftNanus.PhoneBook.Domain.Abstractions;
using MiasoftNanus.PhoneBook.Domain.Abstractions.Pagination;
using MiasoftNanus.PhoneBook.Domain.Abstractions.Services;
using MiasoftNanus.PhoneBook.Domain.Agendas.Entities;
using MiasoftNanus.PhoneBook.Domain.Agendas.Queries;

namespace MiasoftNanus.PhoneBook.Domain.Agendas.Services;

/// <summary>
/// Provides a contract for managing agenda entities.
/// </summary>
public interface IAgendaService : ICrudService<Agenda, Guid>
{
    /// <summary>
    /// Asynchronously retrieves one page of the agendas that match the criteria.
    /// </summary>
    /// <param name="criteria">The search, filters and order to apply.</param>
    /// <param name="pageRequest">The page to retrieve.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the page of agendas. It has no items when the page does not exist.</returns>
    Task<Result<PagedResult<Agenda>>> GetPagedAsync(
        AgendaListCriteria criteria,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously applies a partial update to an existing agenda.
    /// </summary>
    /// <param name="id">The unique identifier of the agenda to be updated.</param>
    /// <param name="data">The values to change; unset members keep their current value.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the updated agenda, or an error if the operation failed.</returns>
    Task<Result<Agenda>> PatchAsync(Guid id, AgendaPatchData data, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously stores a new photo for an existing agenda and updates its image path.
    /// </summary>
    /// <param name="id">The unique identifier of the agenda.</param>
    /// <param name="content">The photo content. The caller owns the stream.</param>
    /// <param name="fileName">The original file name; only its extension is used.</param>
    /// <param name="length">The photo size in bytes.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the updated agenda, or an error if the operation failed.</returns>
    Task<Result<Agenda>> UploadPhotoAsync(
        Guid id,
        Stream content,
        string fileName,
        long length,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously opens the stored photo of an agenda.
    /// </summary>
    /// <param name="id">The unique identifier of the agenda.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result containing the photo, or an error if the agenda or its photo does not exist.</returns>
    Task<Result<AgendaPhoto>> GetPhotoAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously removes the photo of an existing agenda and deletes the stored file.
    /// </summary>
    /// <param name="id">The unique identifier of the agenda.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A result indicating success or an error if the agenda or its photo does not exist.</returns>
    Task<Result> DeletePhotoAsync(Guid id, CancellationToken cancellationToken = default);
}
