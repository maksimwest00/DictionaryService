using System.Text.Json;
using FluentValidation;
using Shared.Kernel;

namespace DictionaryService.Application.Departments.Queries.GetDepartmentsByFilters;

public class GetDepartmentsByFiltersValidator : AbstractValidator<GetDepartmentsByFiltersQuery>
{
    public GetDepartmentsByFiltersValidator()
    {
        RuleFor(x => x.Search)
            .Must(x => x == null || x.Length <= 150)
            .WithMessage(CreateValidationErrorMessage("search.too.long", ["Search must be at most 150 characters"], "Search"));

        RuleFor(x => x.SortBy)
            .Must(x => x == null || new[] { "name", "created_at" }.Contains(x))
            .WithMessage(CreateValidationErrorMessage("sortBy.invalid", ["SortBy must be one of: name, created_at"], "SortBy"));

        RuleFor(x => x.SortDir)
            .Must(x => x == null || new[] { "asc", "desc" }.Contains(x))
            .WithMessage(CreateValidationErrorMessage("sortDir.invalid", ["SortDir must be asc or desc"], "SortDir"));

        RuleFor(x => x.Page)
            .Must(x => x >= 1)
            .WithMessage(CreateValidationErrorMessage("page.invalid", ["Page must be at least 1"], "Page"));

        RuleFor(x => x.PageSize)
            .Must(x => x >= 1 && x <= 100)
            .WithMessage(CreateValidationErrorMessage("pageSize.invalid", ["PageSize must be between 1 and 100"], "PageSize"));
    }

    private static string CreateValidationErrorMessage(string code, string[] messages, string? invalidField = null)
    {
        var error = Error.Validation(code, messages, invalidField);
        return JsonSerializer.Serialize(error);
    }
}