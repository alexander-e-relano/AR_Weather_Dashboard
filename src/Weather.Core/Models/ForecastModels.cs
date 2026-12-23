namespace Weather.Core.Models;

public sealed class ForecastBundle
{
    public required double Latitude { get; init; }
    public required double Longitude { get; init; }
    public required string Timezone { get; init; }
    public required int UtcOffsetSeconds { get; init; }
    public required CurrentConditions Current { get; init; }
    public required IReadOnlyList<HourlyPoint> Hourly { get; init; }
    public required IReadOnlyList<DailyPoint> Daily { get; init; }
    public required IReadOnlyList<MinutelyPoint> Minutely15 { get; init; }
    public DateTimeOffset FetchedAtUtc { get; init; }
}

public sealed class CurrentConditions
{
    public required DateTimeOffset Time { get; init; }
    public double TemperatureC { get; init; }
    public double ApparentTemperatureC { get; init; }
    public int RelativeHumidity { get; init; }
    public double DewPointC { get; init; }
    public double SurfacePressureHpa { get; init; }
    public double WindSpeedKmh { get; init; }
    public double WindGustsKmh { get; init; }
    public int WindDirectionDeg { get; init; }
    public double UvIndex { get; init; }
    public double VisibilityM { get; init; }
    public int WeatherCode { get; init; }
    public bool IsDay { get; init; }
    public double PrecipitationMm { get; init; }
    public int CloudCover { get; init; }
}

public sealed class HourlyPoint
{
    public required DateTimeOffset Time { get; init; }
    public double TemperatureC { get; init; }
    public double ApparentTemperatureC { get; init; }
    public int PrecipitationProbability { get; init; }
    public double PrecipitationMm { get; init; }
    public int WeatherCode { get; init; }
    public double WindSpeedKmh { get; init; }
    public int WindDirectionDeg { get; init; }
    public bool IsDay { get; init; }
    public double UvIndex { get; init; }
    public int RelativeHumidity { get; init; }
}

public sealed class DailyPoint
{
    public required DateOnly Date { get; init; }
    public int WeatherCode { get; init; }
    public double TemperatureMaxC { get; init; }
    public double TemperatureMinC { get; init; }
    public int PrecipitationProbabilityMax { get; init; }
    public double PrecipitationSumMm { get; init; }
    public DateTimeOffset? Sunrise { get; init; }
    public DateTimeOffset? Sunset { get; init; }
    public double UvIndexMax { get; init; }
    public double WindSpeedMaxKmh { get; init; }
    public double WindGustsMaxKmh { get; init; }
    public int WindDirectionDominantDeg { get; init; }
}

public sealed class MinutelyPoint
{
    public required DateTimeOffset Time { get; init; }
    public double PrecipitationMm { get; init; }
    public int WeatherCode { get; init; }
}
