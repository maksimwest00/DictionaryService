using Shared.Core.Abstractions;

namespace DictionaryService.Application.Positions.Queries.GetPositions;

public record GetPositionsQuery(
    Guid? DepartmentId = null,
    string? SortBy = "created_at",
    string? SortDir = "asc",
    int Page = 1,
    int PageSize = 20) : IQuery;
