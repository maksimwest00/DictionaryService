using System.Net;
using System.Net.Http.Json;
using DictionaryService.Contracts.Positions;
using DictionaryService.Contracts.Shared;
using DictionaryService.IntegrationTests.Infrastructure;
using Shared.Framework.ResponseExtensions;

namespace DictionaryService.IntegrationTests.Positions.Queries.GetPositions;

public class GetPositionsTests : DictionaryBaseTests
{
    public GetPositionsTests(DictionaryTestWebFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task GetPositions_With_Default_Params_Should_Succeed()
    {
        // Arrange
        await CreatePosition("Должность1");
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        using var response = await client.GetAsync(
            "/api/positions",
            cancellationToken);

        var envelope = await response.Content.ReadFromJsonAsync<Envelope<PagedResult<PositionListItemResponse>>>(cancellationToken);
        var result = envelope?.Result;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(envelope);
        Assert.NotNull(result);
        Assert.True(result.Data.Count > 0);
    }

    [Fact]
    public async Task GetPositions_With_Invalid_PageSize_Should_Return_ValidationError()
    {
        // Arrange
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        using var response = await client.GetAsync(
            "/api/positions?pageSize=0",
            cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetPositions_With_DepartmentId_Should_Filter_Results()
    {
        // Arrange
        Guid locationId = await CreateLocationDb("Локация1");
        Guid departmentId = await CreateDepartmentDb(locationId, "Подразделение1", "pppa");
        
        Guid positionId1 = await CreatePosition("Должность1");
        Guid positionId2 = await CreatePosition("Должность2");
        
        // Link position1 to department via API
        using var client = this.CreateClient();
        await client.PostAsync(
            $"/api/departments/{departmentId}/positions/{positionId1}",
            null,
            CancellationToken.None);
        
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var response = await client.GetAsync(
            $"/api/positions?departmentId={departmentId}",
            cancellationToken);

        var envelope = await response.Content.ReadFromJsonAsync<Envelope<PagedResult<PositionListItemResponse>>>(cancellationToken);
        var result = envelope?.Result;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(envelope);
        Assert.NotNull(result);
        Assert.Single(result.Data);
        Assert.Equal("Должность1", result.Data.First().Name);
    }

    [Fact]
    public async Task GetPositions_With_Pagination_Should_Return_Correct_Page()
    {
        // Arrange
        for (int i = 0; i < 5; i++)
        {
            await CreatePosition($"Должность{i + 1}");
        }
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        using var response = await client.GetAsync(
            "/api/positions?page=1&pageSize=2",
            cancellationToken);

        var envelope = await response.Content.ReadFromJsonAsync<Envelope<PagedResult<PositionListItemResponse>>>(cancellationToken);
        var result = envelope?.Result;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(envelope);
        Assert.NotNull(result);
        Assert.Equal(2, result.Data.Count);
    }

    [Fact]
    public async Task GetPositions_With_SortBy_Should_Order_Results()
    {
        // Arrange
        await CreatePosition("B_Position");
        await CreatePosition("A_Position");
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        using var response = await client.GetAsync(
            "/api/positions?sortBy=name&sortDir=asc",
            cancellationToken);

        var envelope = await response.Content.ReadFromJsonAsync<Envelope<PagedResult<PositionListItemResponse>>>(cancellationToken);
        var result = envelope?.Result;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(envelope);
        Assert.NotNull(result);
        Assert.True(result.Data.Count >= 2);
        Assert.Equal("A_Position", result.Data.First().Name);
    }
}
