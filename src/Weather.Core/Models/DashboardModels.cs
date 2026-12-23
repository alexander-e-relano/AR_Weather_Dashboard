namespace Weather.Core.Models;

public enum WeatherDataSource
{
    OpenMeteo,
    MetNorway
}

public enum DataSourcePreference
{
    Auto,
    OpenMeteo,
    MetNorway
}

public enum WeatherBackgroundKind
{
    ClearDay,
    ClearNight,
    Cloudy,
    Rain,
    Thunderstorm,
    Snow,
    Fog
}

public sealed class RainViewerFrame
{
    public required long UnixTime { get; init; }
    public required string Path { get; init; }
    public required string TileUrlTemplate { get; init; }
}

public sealed class HistoricalDayStats
{
    public required DateOnly Date { get; init; }
    public double HighC { get; init; }
    public double LowC { get; init; }
    public double MeanC { get; init; }
    public double PrecipitationMm { get; init; }
}

public sealed class HistoricalComparison
{
    public required HistoricalDayStats Today { get; init; }
    public HistoricalDayStats? LastYear { get; init; }
    public HistoricalDayStats? FiveYearAverage { get; init; }
}

public sealed class MarineOutlookDay
{
    public required DateOnly Date { get; init; }
    public double WaveHeightMaxM { get; init; }
    public int WaveDirectionDeg { get; init; }
    public double WavePeriodMaxS { get; init; }
}

public sealed class MarineSnapshot
{
    public bool IsAvailable { get; init; }
    public DateTimeOffset? Time { get; init; }
    public double WaveHeightM { get; init; }
    public double WavePeriodS { get; init; }
    public int WaveDirectionDeg { get; init; }
    public double SwellHeightM { get; init; }
    public int SwellDirectionDeg { get; init; }
    public IReadOnlyList<MarineOutlookDay> Outlook { get; init; } = [];
}

public static class DashboardCards
{
    public const string Hourly = "hourly";
    public const string Rain = "rain";
    public const string Daily = "daily";
    public const string Radar = "radar";
    public const string Details = "details";
    public const string AirQuality = "airQuality";
    public const string Marine = "marine";
    public const string Historical = "historical";

    public static readonly IReadOnlyList<string> DefaultOrder =
    [
        Hourly, Rain, Daily, Radar, Details, AirQuality, Marine, Historical
    ];

    public static string Title(string id) => id switch
    {
        Hourly => "Hourly forecast",
        Rain => "Next 2 hours",
        Daily => "10-day forecast",
        Radar => "Precipitation radar",
        Details => "Weather details",
        AirQuality => "Air quality",
        Marine => "Marine conditions",
        Historical => "Historical comparison",
        _ => id
    };
}
