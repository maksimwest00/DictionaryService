using CSharpFunctionalExtensions;
using DictionaryService.Domain.Locations;
using FluentValidation;
using Shared.Core.Abstractions;
using Shared.Core.Database;
using Shared.Core.Validation.ValidationExtensions;
using Shared.Kernel;

namespace DictionaryService.Application.Locations.Commands.UpdateLocation;

public class UpdateLocationHandler : ICommandHandler<Guid, UpdateLocationCommand>
{
    private readonly ILocationRepository _locationRepository;
    private readonly IValidator<UpdateLocationCommand> _validator;
    private readonly ITransactionManager _transactionManager;

    public UpdateLocationHandler(
        ILocationRepository locationRepository,
        IValidator<UpdateLocationCommand> validator,
        ITransactionManager transactionManager)
    {
        _locationRepository = locationRepository;
        _validator = validator;
        _transactionManager = transactionManager;
    }

    public async Task<Result<Guid, Error>> HandleAsync(
        UpdateLocationCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
        {
            return validationResult.ToError();
        }

        var nameLocationResult = Name.Create(command.Request.Name);

        var addressLocationResult = Address.Create(
            command.Request.Address.City,
            command.Request.Address.Street,
            command.Request.Address.Building,
            command.Request.Address.RoomNumber);

        Location location = new(
            nameLocationResult.Value,
            addressLocationResult.Value,
            command.Request.Timezone);

        var transactionScopeResult = await _transactionManager.BeginTransactionAsync(cancellationToken);

        if (transactionScopeResult.IsFailure)
        {
            return transactionScopeResult.Error;
        }

        using var transactionScope = transactionScopeResult.Value;

        var locationResult = await _locationRepository.GetByIdAsync(command.Id, cancellationToken);

        if (locationResult.IsFailure)
        {
            transactionScope.Rollback();
            return locationResult.Error;
        }

        locationResult.Value.Update(
            nameLocationResult.Value,
            addressLocationResult.Value,
            command.Request.Timezone);

        var saveResult = await _transactionManager.SaveChangesAsync(cancellationToken);

        if (saveResult.IsFailure)
        {
            transactionScope.Rollback();
            return saveResult.Error;
        }

        var commitedResult = transactionScope.Commit();

        if (commitedResult.IsFailure)
        {
            transactionScope.Rollback();
            return commitedResult.Error;
        }

        return locationResult.Value.Id;
    }
}
