namespace DictionaryService.Contracts.Locations.GetLocationsByFilters;

public record LocationListItemResponse
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }

    public int DepartmentCount { get; init; }

    public AddressDto Address { get; init; } = null!;

    public string TimeZone { get; init; } = null!;
}

public record AddressDto(
    string City,
    string Street,
    string Building,
    string RoomNumber);
