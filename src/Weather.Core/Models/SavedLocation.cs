namespace Weather.Core.Models;

public sealed record SavedLocation
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? Region { get; init; }
    public string? Country { get; init; }
    public required double Latitude { get; init; }
    public required double Longitude { get; init; }
    public string? Timezone { get; init; }

    public string DisplayName =>
        string.IsNullOrWhiteSpace(Region) || string.Equals(Region, Name, StringComparison.OrdinalIgnoreCase)
            ? Name
            : $"{Name}, {Region}";

    public string Subtitle
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Country) && !string.IsNullOrWhiteSpace(Region)
                && !string.Equals(Region, Name, StringComparison.OrdinalIgnoreCase))
            {
                return $"{Region}, {Country}";
            }

            return Country ?? Region ?? string.Empty;
        }
    }

    public static string CreateId(double latitude, double longitude) =>
        $"{latitude:F4},{longitude:F4}";
}
