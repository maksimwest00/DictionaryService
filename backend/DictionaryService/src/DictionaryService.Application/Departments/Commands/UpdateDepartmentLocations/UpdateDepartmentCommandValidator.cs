using System.Text.Json;
using FluentValidation;
using Shared.Kernel;

namespace DictionaryService.Application.Departments.Commands.UpdateDepartmentLocations;

public class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentLocationsCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(x => x.Request.LocationIds)
            .NotEmpty().WithMessage(CreateValidationErrorMessage("locationIds.empty", ["LocationIds cannot be empty"], "LocationIds"))
            .Must(HaveNoDuplicates).WithMessage(CreateValidationErrorMessage("locationIds.duplicates", ["LocationIds must not contain duplicates"], "LocationIds"));
    }

    private bool HaveNoDuplicates(Guid[] locationIds)
    {
        if (locationIds.Length == 0)
        {
            return false;
        }

        return locationIds.Length == locationIds.Distinct().Count();
    }

    private static string CreateValidationErrorMessage(string code, string[] messages, string? invalidField = null)
    {
        var error = Error.Validation(code, messages, invalidField);
        return JsonSerializer.Serialize(error);
    }
}