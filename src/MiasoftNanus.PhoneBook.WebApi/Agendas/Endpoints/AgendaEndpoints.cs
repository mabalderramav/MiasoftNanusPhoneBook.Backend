using MiasoftNanus.PhoneBook.Domain.Abstractions.Pagination;
using MiasoftNanus.PhoneBook.Domain.Agendas.Errors;
using MiasoftNanus.PhoneBook.Domain.Agendas.Services;
using MiasoftNanus.PhoneBook.WebApi.Agendas.Dtos;
using MiasoftNanus.PhoneBook.WebApi.Agendas.Mappers;
using MiasoftNanus.PhoneBook.WebApi.Config;
using MiasoftNanus.PhoneBook.WebApi.Shared;
using MiasoftNanus.PhoneBook.WebApi.Shared.Dtos;
using MiasoftNanus.PhoneBook.WebApi.Shared.Mappers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;

namespace MiasoftNanus.PhoneBook.WebApi.Agendas.Endpoints;

/// <summary>
/// Provides extension methods for mapping agenda-related endpoints.
/// </summary>
public static class AgendaEndpoints
{
    // Multipart overhead on top of the 2 MB photo rule of UploadPhotoAgendaCommandHandler.
    private const long MaxPhotoRequestSize = 3 * 1024 * 1024;

    private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

    public static void MapAgendaEndpoints(this IEndpointRouteBuilder app)
    {
        var agendaGroup = app.MapGroup("/api/v1/agendas")
            .WithGroupName("v1")
            .WithTags("Agendas")
            .WithDescription("Endpoints for managing agendas and their photos.");
        agendaGroup.MapGet("/", GetAgendaAll)
            .WithSummary("Search, filter and sort agendas by page")
            .WithDescription(
                "Gets one page of agendas, with the total number of matching records and pages. Filters are combined " +
                "with AND. 'search' finds text, ignoring case, in the code, full name, email, phone numbers, " +
                "workstation name and code, location code and creator user name. 'sortBy' accepts " +
                "fullName (default), code, directLine, internal, corporate, directAccess, workstation, location, " +
                "enabled or userCreated; any other value returns 400. " +
                $"'page' starts at {PageRequest.DefaultPage} (default). 'pageSize' defaults to " +
                $"{PageRequest.DefaultPageSize}, with a maximum of {PageRequest.MaxPageSize}. Out-of-range values " +
                "are adjusted, and a page past the last one returns an empty 'data' array.")
            .Produces<PagedResponseDto<AgendaDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest);
        agendaGroup.MapGet($"/{{id:guid}}", GetAgendaById)
            .WithSummary("Get agenda by ID")
            .WithDescription("Gets an agenda by its ID.")
            .Produces<AgendaDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);
        agendaGroup.MapPost("/", CreateAgenda)
            .WithSummary("Create agenda")
            .WithDescription("Creates a new agenda.")
            .Produces<AgendaDto>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);
        agendaGroup.MapPut($"/{{id:guid}}", UpdateAgenda)
            .WithSummary("Update agenda")
            .WithDescription("Updates an existing agenda.")
            .Produces<AgendaDto>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
        agendaGroup.MapPatch($"/{{id:guid}}", PatchAgenda)
            .WithSummary("Patch agenda")
            .WithDescription(
                "Partially updates an agenda using JSON Merge Patch (application/merge-patch+json). " +
                "Only the fields sent are changed.")
            .Accepts<PatchAgendaDto>("application/merge-patch+json", "application/json")
            .Produces<AgendaDto>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
        agendaGroup.MapDelete($"/{{id:guid}}", DeleteAgenda)
            .WithSummary("Delete agenda")
            .WithDescription("Deletes an agenda by its ID. Requires the admin X-Api-Key header.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);
        agendaGroup.MapPut($"/{{id:guid}}/photo", UploadPhotoAgenda)
            .WithSummary("Upload agenda photo")
            .WithDescription(
                "Uploads or replaces the agenda photo as multipart/form-data (field 'photo'). " +
                "Allowed formats: .jpg, .jpeg, .png, .webp. Max 2 MB photo / 3 MB request.")
            .DisableAntiforgery()
            .WithMetadata(new RequestSizeLimitAttribute(MaxPhotoRequestSize))
            .WithFormOptions(multipartBodyLengthLimit: MaxPhotoRequestSize)
            .Produces<AgendaDto>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
        agendaGroup.MapGet($"/{{id:guid}}/photo", GetPhotoAgenda)
            .WithSummary("Get agenda photo")
            .WithDescription(
                "Downloads the agenda photo. The content type is taken from the stored file extension.")
            .Produces<Stream>(StatusCodes.Status200OK, "image/jpeg",
                "image/png", "image/webp", "application/octet-stream")
            .ProducesProblem(StatusCodes.Status404NotFound);
        agendaGroup.MapDelete($"/{{id:guid}}/photo", DeletePhotoAgenda)
            .WithSummary("Delete agenda photo")
            .WithDescription("Deletes the agenda photo. Requires the admin X-Api-Key header.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetAgendaAll(
        [AsParameters] AgendaListRequestDto request,
        IAgendaService agendaService,
        CancellationToken cancellationToken)
    {
        var criteriaResult = request.ToCriteria();
        if (criteriaResult.IsFailure)
            return TypedResults.BadRequest(ProblemDetailsHelper.CreateBadRequestProblemDetails(criteriaResult));

        var result = await agendaService.GetPagedAsync(
            criteriaResult.Value, PageRequest.Create(request.Page, request.PageSize), cancellationToken);
        if (result.IsFailure)
            return TypedResults.BadRequest(ProblemDetailsHelper.CreateBadRequestProblemDetails(result));

        return TypedResults.Ok(result.Value.ToPagedDto(agenda => agenda.ToDto()));
    }

    private static async Task<IResult> GetAgendaById(
        Guid id,
        IAgendaService agendaService,
        CancellationToken cancellationToken)
    {
        var result = await agendaService.GetByIdAsync(id, cancellationToken);
        if (result.IsFailure)
            return TypedResults.NotFound(ProblemDetailsHelper.CreateNotFoundProblemDetails(result));

        return TypedResults.Ok(result.Value.ToDto());
    }

    private static async Task<IResult> CreateAgenda(
        CreateUpdateAgendaDto createUpdateAgendaDto,
        IAgendaService agendaService,
        CancellationToken cancellationToken)
    {
        var agendaResult = createUpdateAgendaDto.ToEntity();
        if (agendaResult.IsFailure)
            return TypedResults.BadRequest(ProblemDetailsHelper.CreateBadRequestProblemDetails(agendaResult));

        var result = await agendaService.CreateAsync(agendaResult.Value, cancellationToken);
        return result.IsFailure
            ? TypedResults.BadRequest(ProblemDetailsHelper.CreateBadRequestProblemDetails(result))
            : TypedResults.Created($"/api/v1/agendas/{result.Value.Id}", result.Value.ToDto());
    }

    private static async Task<IResult> UpdateAgenda(
        Guid id,
        CreateUpdateAgendaDto createUpdateAgendaDto,
        IAgendaService agendaService,
        CancellationToken cancellationToken)
    {
        var agendaResult = createUpdateAgendaDto.ToEntity();
        if (agendaResult.IsFailure)
            return TypedResults.BadRequest(ProblemDetailsHelper.CreateBadRequestProblemDetails(agendaResult));

        var result = await agendaService.UpdateAsync(id, agendaResult.Value, cancellationToken);
        if (result.IsFailure)
            return ProblemDetailsHelper.ToErrorResult(result, AgendaErrors.AgendaNotFound, AgendaErrors.PhotoNotFound);

        return TypedResults.Ok(result.Value.ToDto());
    }

    private static async Task<IResult> PatchAgenda(
        Guid id,
        PatchAgendaDto patchAgendaDto,
        IAgendaService agendaService,
        CancellationToken cancellationToken)
    {
        var result = await agendaService.PatchAsync(id, patchAgendaDto.ToAgendaPatchData(), cancellationToken);
        if (result.IsFailure)
            return ProblemDetailsHelper.ToErrorResult(result, AgendaErrors.AgendaNotFound, AgendaErrors.PhotoNotFound);

        return TypedResults.Ok(result.Value.ToDto());
    }

    private static async Task<IResult> UploadPhotoAgenda(
        Guid id,
        IFormFile photo,
        IAgendaService agendaService,
        CancellationToken cancellationToken)
    {
        await using var content = photo.OpenReadStream();
        var result = await agendaService.UploadPhotoAsync(
            id, content, photo.FileName, photo.Length, cancellationToken);
        if (result.IsFailure)
            return ProblemDetailsHelper.ToErrorResult(result, AgendaErrors.AgendaNotFound, AgendaErrors.PhotoNotFound);

        return TypedResults.Ok(result.Value.ToDto());
    }

    private static async Task<IResult> GetPhotoAgenda(
        Guid id,
        IAgendaService agendaService,
        CancellationToken cancellationToken)
    {
        var result = await agendaService.GetPhotoAsync(id, cancellationToken);
        if (result.IsFailure)
            return TypedResults.NotFound(ProblemDetailsHelper.CreateNotFoundProblemDetails(result));

        if (!ContentTypeProvider.TryGetContentType(result.Value.FileName, out var contentType))
            contentType = "application/octet-stream";

        // TypedResults.Stream disposes of the stream after the response is written.
        return TypedResults.Stream(result.Value.Content, contentType);
    }

    private static async Task<IResult> DeletePhotoAgenda(
        Guid id,
        [FromHeader(Name = "X-Api-Key")] string? apiKey,
        IOptions<ApiConfig> apiConfig,
        IAgendaService agendaService,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(apiKey) || apiKey != apiConfig.Value.TokenAdmin)
        {
            return TypedResults.Unauthorized();
        }

        var result = await agendaService.DeletePhotoAsync(id, cancellationToken);
        if (result.IsFailure)
            return ProblemDetailsHelper.ToErrorResult(result, AgendaErrors.AgendaNotFound, AgendaErrors.PhotoNotFound);

        return TypedResults.NoContent();
    }

    private static async Task<IResult> DeleteAgenda(
        Guid id,
        [FromHeader(Name = "X-Api-Key")] string? apiKey,
        IOptions<ApiConfig> apiConfig,
        IAgendaService agendaService,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(apiKey) || apiKey != apiConfig.Value.TokenAdmin)
        {
            return TypedResults.Unauthorized();
        }

        var result = await agendaService.DeleteAsync(id, cancellationToken);
        return result.IsFailure
            ? TypedResults.NotFound(ProblemDetailsHelper.CreateNotFoundProblemDetails(result))
            : TypedResults.NoContent();
    }
}
