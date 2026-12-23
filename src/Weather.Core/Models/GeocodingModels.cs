namespace Weather.Core.Models;

public sealed class GeocodingResult
{
    public required string Name { get; init; }
    public string? Admin1 { get; init; }
    public string? Country { get; init; }
    public string? CountryCode { get; init; }
    public required double Latitude { get; init; }
    public required double Longitude { get; init; }
    public string? Timezone { get; init; }

    public SavedLocation ToSavedLocation() => new()
    {
        Id = SavedLocation.CreateId(Latitude, Longitude),
        Name = Name,
        Region = Admin1,
        Country = Country,
        Latitude = Latitude,
        Longitude = Longitude,
        Timezone = Timezone
    };
}
