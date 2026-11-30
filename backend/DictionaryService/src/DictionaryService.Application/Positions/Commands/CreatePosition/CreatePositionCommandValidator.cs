using System.Text.Json;
using DictionaryService.Domain.Positions;
using FluentValidation;
using Shared.Core.Validation;
using Shared.Kernel;

namespace DictionaryService.Application.Positions.Commands.CreatePosition;

public class CreatePositionCommandValidator : AbstractValidator<CreatePositionCommand>
{
    public CreatePositionCommandValidator()
    {
        RuleFor(x => x.Request.Name)
            .MustBeValueObject(Name.Create);

        RuleFor(x => x.Request.Description)
            .MustBeValueObject(Description.Create);

        RuleFor(x => x.Request.DepartmentIds)
            .NotEmpty().WithMessage(CreateValidationErrorMessage("departmentIds.empty", ["DepartmentIds cannot be empty"], "DepartmentIds"))
            .Must(HaveNoDuplicates).WithMessage(CreateValidationErrorMessage("departmentIds.duplicates", ["DepartmentIds must not contain duplicates"], "DepartmentIds"));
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