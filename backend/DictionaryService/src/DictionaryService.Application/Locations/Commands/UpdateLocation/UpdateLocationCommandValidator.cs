using DictionaryService.Application.Locations.Commands.CreateLocation;
using DictionaryService.Domain.Locations;
using FluentValidation;
using Shared.Core.Validation;
using Shared.Kernel;

namespace DictionaryService.Application.Locations.Commands.UpdateLocation;

public class UpdateLocationCommandValidator : AbstractValidator<UpdateLocationCommand>
{
    public UpdateLocationCommandValidator()
    {
        RuleFor(x => x.Request.Name)
            .MustBeValueObject(Name.Create);

        RuleFor(x => x.Request.Address)
            .MustBeValueObject(x =>
                Address.Create(
                    x.City,
                    x.Street,
                    x.Building,
                    x.RoomNumber));

        RuleFor(x => x.Request.Timezone)
            .NotEmpty()
            .WithError(GeneralErrors.ValueIsInvalid("Timezone", "value is empty"));
    }
}
