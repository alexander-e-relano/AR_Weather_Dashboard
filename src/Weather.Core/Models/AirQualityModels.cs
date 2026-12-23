namespace Weather.Core.Models;

public sealed class AirQualitySnapshot
{
    public required DateTimeOffset Time { get; init; }
    public int UsAqi { get; init; }
    public double Pm25 { get; init; }
    public double Pm10 { get; init; }
    public DateTimeOffset FetchedAtUtc { get; init; }
}
