using System.Data;
using CSharpFunctionalExtensions;
using Dapper;
using DictionaryService.Application.Database;
using DictionaryService.Contracts.Positions;
using DictionaryService.Contracts.Shared;
using FluentValidation;
using FluentValidation.Results;
using Shared.Core.Abstractions;
using Shared.Core.Validation.ValidationExtensions;
using Shared.Kernel;

namespace DictionaryService.Application.Positions.Queries.GetPositions;

public class GetPositionsHandler : IQueryHandler<PagedResult<PositionListItemResponse>, GetPositionsQuery>
{
    private static readonly Dictionary<string, string> _sortColumns =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = "name",
            ["created_at"] = "created_at",
        };

    private static readonly Dictionary<string, string> _sortDirections =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["asc"] = "ASC",
            ["desc"] = "DESC",
        };

    private readonly IValidator<GetPositionsQuery> _validator;
    private readonly IReadDbConnectionFactory _readDbConnectionFactory;

    public GetPositionsHandler(
        IValidator<GetPositionsQuery> validator,
        IReadDbConnectionFactory readDbConnectionFactory)
    {
        _validator = validator;
        _readDbConnectionFactory = readDbConnectionFactory;
    }

    public async Task<Result<PagedResult<PositionListItemResponse>, Error>> HandleAsync(
        GetPositionsQuery query,
        CancellationToken cancellationToken)
    {
        ValidationResult? validationResult =
            await _validator.ValidateAsync(query, cancellationToken);

        if (!validationResult.IsValid)
        {
            return validationResult.ToError();
        }

        using IDbConnection connection =
            await _readDbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        conditions.Add("p.is_active = true");

        if (query.DepartmentId.HasValue)
        {
            conditions.Add("EXISTS (SELECT 1 FROM department_positions dp WHERE dp.position_id = p.id AND dp.department_id = @departmentId)");
            parameters.Add("@departmentId", query.DepartmentId.Value);
        }

        string whereClause = conditions.Count > 0
            ? "WHERE " + string.Join(" AND ", conditions)
            : string.Empty;

        parameters.Add("@pageSize", query.PageSize);
        parameters.Add("@offset", (query.Page - 1) * query.PageSize);

        string sortColumn = _sortColumns.TryGetValue(query.SortBy ?? string.Empty, out string? col)
            ? col
            : "created_at";

        string sortDir = _sortDirections.TryGetValue(query.SortDir ?? string.Empty, out string? dir)
            ? dir
            : "DESC";

        string orderByClause = $"ORDER BY {sortColumn} {sortDir}";

        string cte = $"""
                             WITH filtered AS (
                                 SELECT p.id,
                                        p.name,
                                        p.description,
                                        p.created_at,
                                        p.updated_at,
                                        p.is_active,
                                        (SELECT COUNT(*) FROM department_positions dp WHERE dp.position_id = p.id) as department_count
                                 FROM positions AS p
                                 {whereClause}
                             )
                            """;

        long totalCount = await connection.ExecuteScalarAsync<long>(
            $"""
                {cte}
                
                SELECT COUNT(*) AS total_count
                FROM filtered;
             """, parameters);

        var positions =
            await connection.QueryAsync<PositionListItemResponse>(
                $"""
                        {cte}
                        
                        SELECT  id,
                                name,
                                description,
                                created_at as CreatedAt,
                                updated_at as UpdatedAt,
                                is_active as IsActive,
                                department_count as DepartmentCount
                        FROM filtered
                        {orderByClause}
                        LIMIT @pageSize
                        OFFSET @offset;
                    """,
                param: parameters);

        var response = new PagedResult<PositionListItemResponse>
        {
            Data = positions.ToList(),
            PageNumber = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount,
        };

        return response;
    }
}
