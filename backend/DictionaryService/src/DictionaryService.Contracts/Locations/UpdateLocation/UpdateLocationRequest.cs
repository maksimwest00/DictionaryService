namespace DictionaryService.Contracts.Locations.UpdateLocation;

public record UpdateLocationRequest
{
    public string Name { get; init; }
    public AddressDto Address { get; init; }
    public string Timezone { get; init; }
}

public record AddressDto(
    string City,
    string Street,
    string Building,
    string RoomNumber);
