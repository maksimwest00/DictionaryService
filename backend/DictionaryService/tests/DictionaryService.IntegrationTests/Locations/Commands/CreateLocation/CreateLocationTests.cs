using System.Net;
using System.Net.Http.Json;
using DictionaryService.Contracts.Locations.CreateLocation;
using DictionaryService.IntegrationTests.Infrastructure;
using Shared.Framework.ResponseExtensions;
using Microsoft.EntityFrameworkCore;

namespace DictionaryService.IntegrationTests.Locations.Commands.CreateLocation;

public class CreateLocationTests : DictionaryBaseTests
{
    public CreateLocationTests(DictionaryTestWebFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task CreateLocation_With_Valid_Data_Should_Succeed()
    {
        // Arrange
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        CreateLocationRequest request = new(
            "Локация",
            new AddressDto("Россия", "город", "улица", "улица Пушкина"),
            "TimeZone");

        using var response = await client.PostAsJsonAsync(
            "/api/locations",
            request,
            cancellationToken: cancellationToken);

        var envelope = await response.Content.ReadFromJsonAsync<Envelope<Guid>>(cancellationToken);

        // Assert
        await ExecuteInDb(async db =>
        {
            var location = await db.Locations
                .FirstOrDefaultAsync(l => l.Id == envelope!.Result, cancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(envelope);
            Assert.NotEqual(Guid.Empty, envelope!.Result);
            Assert.NotNull(location);
        });
    }

    [Fact]
    public async Task CreateLocation_With_Empty_Name_Should_Return_ValidationError()
    {
        // Arrange
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        CreateLocationRequest request = new(
            "",
            new AddressDto("Россия", "город", "улица", "улица Пушкина"),
            "TimeZone");

        using var response = await client.PostAsJsonAsync(
            "/api/locations",
            request,
            cancellationToken: cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateLocation_With_Short_Name_Should_Return_ValidationError()
    {
        // Arrange
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        CreateLocationRequest request = new(
            "ab",
            new AddressDto("Россия", "город", "улица", "улица Пушкина"),
            "TimeZone");

        using var response = await client.PostAsJsonAsync(
            "/api/locations",
            request,
            cancellationToken: cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateLocation_With_Too_Long_Name_Should_Return_ValidationError()
    {
        // Arrange
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        CreateLocationRequest request = new(
            new string('a', 121),
            new AddressDto("Россия", "город", "улица", "улица Пушкина"),
            "TimeZone");

        using var response = await client.PostAsJsonAsync(
            "/api/locations",
            request,
            cancellationToken: cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateLocation_With_Empty_City_Should_Return_ValidationError()
    {
        // Arrange
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        CreateLocationRequest request = new(
            "Локация",
            new AddressDto("", "город", "улица", "улица Пушкина"),
            "TimeZone");

        using var response = await client.PostAsJsonAsync(
            "/api/locations",
            request,
            cancellationToken: cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateLocation_With_Empty_Street_Should_Return_ValidationError()
    {
        // Arrange
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        CreateLocationRequest request = new(
            "Локация",
            new AddressDto("Россия", "", "улица", "улица Пушкина"),
            "TimeZone");

        using var response = await client.PostAsJsonAsync(
            "/api/locations",
            request,
            cancellationToken: cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateLocation_With_Empty_Building_Should_Return_ValidationError()
    {
        // Arrange
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        CreateLocationRequest request = new(
            "Локация",
            new AddressDto("Россия", "город", "", "улица Пушкина"),
            "TimeZone");

        using var response = await client.PostAsJsonAsync(
            "/api/locations",
            request,
            cancellationToken: cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateLocation_With_Empty_RoomNumber_Should_Return_ValidationError()
    {
        // Arrange
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        CreateLocationRequest request = new(
            "Локация",
            new AddressDto("Россия", "город", "улица", ""),
            "TimeZone");

        using var response = await client.PostAsJsonAsync(
            "/api/locations",
            request,
            cancellationToken: cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateLocation_With_Empty_Timezone_Should_Return_ValidationError()
    {
        // Arrange
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        using var client = this.CreateClient();

        CreateLocationRequest request = new(
            "Локация",
            new AddressDto("Россия", "город", "улица", "улица Пушкина"),
            "");

        using var response = await client.PostAsJsonAsync(
            "/api/locations",
            request,
            cancellationToken: cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
