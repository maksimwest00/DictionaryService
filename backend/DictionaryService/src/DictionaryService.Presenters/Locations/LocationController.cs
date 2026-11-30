using DictionaryService.Application.Locations.Commands.CreateLocation;
using DictionaryService.Application.Locations.Commands.DeleteLocation;
using DictionaryService.Application.Locations.Commands.UpdateLocation;
using DictionaryService.Application.Locations.Queries.GetLocationById;
using DictionaryService.Application.Locations.Queries.GetLocationsByFilters;
using DictionaryService.Contracts.Locations.CreateLocation;
using DictionaryService.Contracts.Locations.GetLocationById;
using DictionaryService.Contracts.Locations.GetLocationsByFilters;
using DictionaryService.Contracts.Locations.GetTop;
using DictionaryService.Contracts.Locations.UpdateLocation;
using DictionaryService.Contracts.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Shared.Core.Abstractions;
using Shared.Framework.ResponseExtensions;

namespace DictionaryService.Presenters.Locations;

[ApiController]
[Route("/api/locations")]
public class LocationController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateLocationRequest request,
        [FromServices] ILogger<LocationController> logger,
        [FromServices] ICommandHandler<Guid, CreateLocationCommand> handler,
        CancellationToken cancellationToken)
    {
        var command = new CreateLocationCommand(request);

        var createResult = await handler.HandleAsync(command, cancellationToken);

        if (createResult.IsSuccess)
        {
            logger.LogInformation("Локация успешно создана с id: {CreateResultValue}", createResult.Value);
        }
        else
        {
            logger.LogInformation("Ошибка создания локации: {ErrorMessage}", string.Join(',', createResult.Error.Messages));
        }

        return createResult.IsFailure ? createResult.Error.ToResponse() : Ok(Envelope.Ok(createResult.Value));
    }

    [HttpGet("{id:Guid}")]
    public async Task<IActionResult> GetByIdAsync(
        [FromRoute] Guid id,
        [FromServices] ILogger<LocationController> logger,
        [FromServices] IQueryHandler<GetLocationByIdResponse, GetLocationByIdQuery> handler,
        CancellationToken cancellationToken)
    {
        var query = new GetLocationByIdQuery(id);

        var result = await handler.HandleAsync(query, cancellationToken);

        if (result.IsSuccess)
        {
            logger.LogInformation("Локация успешно получена id: {id}", query.Id);
        }
        else
        {
            logger.LogInformation(
                "Ошибка получения локации: {ErrorMessage}",
                string.Join(',', result.Error.Messages));
        }

        return result.IsFailure ? result.Error.ToResponse() : Ok(Envelope.Ok(result.Value));
    }

    [HttpGet("top")]
    public async Task<IActionResult> GetTop(
        [FromServices] ILogger<LocationController> logger,
        [FromServices] IQueryHandler<GetTopResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);

        if (result.IsSuccess)
        {
            logger.LogInformation("Топ локаций успешно получен");
        }
        else
        {
            logger.LogInformation(
                "Ошибка получения топа локаций: {ErrorMessage}",
                string.Join(',', result.Error.Messages));
        }

        return result.IsFailure ? result.Error.ToResponse() : Ok(Envelope.Ok(result.Value));
    }

    [HttpGet]
    public async Task<IActionResult> GetLocationsByFiltersAsync(
        [FromQuery] GetLocationsByFiltersQuery query,
        [FromServices] ILogger<LocationController> logger,
        [FromServices] IQueryHandler<PagedResult<LocationListItemResponse>, GetLocationsByFiltersQuery> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(query, cancellationToken);

        if (result.IsSuccess)
        {
            logger.LogInformation("Локации успешно получены");
        }
        else
        {
            logger.LogInformation(
                "Ошибка получения локаций: {ErrorMessage}",
                string.Join(',', result.Error.Messages));
        }

        return result.IsFailure ? result.Error.ToResponse() : Ok(Envelope.Ok(result.Value));
    }

    [HttpPatch("{id:Guid}")]
    public async Task<IActionResult> UpdateAsync(
        [FromRoute] Guid id,
        [FromBody] UpdateLocationRequest request,
        [FromServices] ILogger<LocationController> logger,
        [FromServices] ICommandHandler<Guid, UpdateLocationCommand> handler,
        CancellationToken cancellationToken)
    {
        var command = new UpdateLocationCommand(id, request);

        var updateResult = await handler.HandleAsync(command, cancellationToken);

        if (updateResult.IsSuccess)
        {
            logger.LogInformation("Локация успешно обновлена id: {id}", command.Id);
        }
        else
        {
            logger.LogInformation(
                "Ошибка обновления локации: {ErrorMessage}",
                string.Join(',', updateResult.Error.Messages));
        }

        return updateResult.IsFailure ? updateResult.Error.ToResponse() : Ok(Envelope.Ok(updateResult.Value));
    }

    [HttpDelete("{id:Guid}")]
    public async Task<IActionResult> DeleteAsync(
        [FromRoute] Guid id,
        [FromServices] ILogger<LocationController> logger,
        [FromServices] ICommandHandler<DeleteLocationCommand> handler,
        CancellationToken cancellationToken)
    {
        var command = new DeleteLocationCommand(id);

        var deleteResult = await handler.HandleAsync(command, cancellationToken);

        if (deleteResult.IsSuccess)
        {
            logger.LogInformation("Локация успешно удалена id: {id}", command.Id);
        }
        else
        {
            logger.LogInformation(
                "Ошибка удаления локации: {ErrorMessage}",
                string.Join(',', deleteResult.Error.Messages));
        }

        return deleteResult.IsFailure ? deleteResult.Error.ToResponse() : Ok(Envelope.Ok());
    }
}
