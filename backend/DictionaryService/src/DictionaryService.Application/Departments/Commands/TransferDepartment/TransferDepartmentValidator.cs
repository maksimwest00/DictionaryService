using System.Text.Json;
using FluentValidation;
using Shared.Kernel;

namespace DictionaryService.Application.Departments.Commands.TransferDepartment;

public class TransferDepartmentValidator : AbstractValidator<TransferDepartmentCommand>
{
    public TransferDepartmentValidator()
    {
        RuleFor(x => x.Request.ParentId)
            .NotEqual(x => x.DepartmentId)
            .When(x => x.Request.ParentId.HasValue)
            .WithMessage(CreateValidationErrorMessage("value.is.invalid", ["Department cannot be its own parent"], "ParentId"));
    }

    private static string CreateValidationErrorMessage(string code, string[] messages, string? invalidField = null)
    {
        var error = Error.Validation(code, messages, invalidField);
        return JsonSerializer.Serialize(error);
    }
}