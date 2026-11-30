using FluentValidation;

namespace DictionaryService.Application.Positions.Queries.GetPositions;

public class GetPositionsQueryValidator : AbstractValidator<GetPositionsQuery>
{
    public GetPositionsQueryValidator()
    {
        RuleFor(x => x.SortBy)
            .Must(x => x == null || new[] { "name", "created_at" }.Contains(x));

        RuleFor(x => x.SortDir)
            .Must(x => x == null || new[] { "asc", "desc" }.Contains(x));

        RuleFor(x => x.Page)
            .Must(x => x >= 1);

        RuleFor(x => x.PageSize)
            .Must(x => x >= 1 && x <= 100)
            .WithMessage("PageSize должен быть от 1 до 100");
    }
}
