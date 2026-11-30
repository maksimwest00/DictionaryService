using System.Text.Json;
using DictionaryService.Domain.Departments;
using FluentValidation;
using Shared.Core.Validation;
using Shared.Kernel;

namespace DictionaryService.Application.Departments.Commands.CreateDepartment;

public class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentCommandValidator()
    {
        RuleFor(x => x.Request.Name)
            .MustBeValueObject(Name.Create);

        RuleFor(x => x.Request.Identifier)
            .MustBeValueObject(Identifier.Create);

        RuleFor(x => x.Request.LocationIds)
            .NotEmpty().WithMessage(CreateValidationErrorMessage("locationIds.empty", ["LocationIds не может быть пустым массивом"], "LocationIds"))
            .Must(HaveNoDuplicates).WithMessage(CreateValidationErrorMessage("locationIds.duplicates", ["LocationIds не должен содержать дубликатов"], "LocationIds"));
    }

    private bool HaveNoDuplicates(Guid[] locationIds)
    {
        if (locationIds.Length == 0)
        {
            return true;
        }

        return locationIds.Length == locationIds.Distinct().Count();
    }

    private static string CreateValidationErrorMessage(string code, string[] messages, string? invalidField = null)
    {
        var error = Error.Validation(code, messages, invalidField);
        return JsonSerializer.Serialize(error);
    }
}