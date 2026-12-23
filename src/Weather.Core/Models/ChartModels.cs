namespace Weather.Core.Models;

public readonly record struct ChartPoint(double X, double Y);

public sealed class TemperatureChartGeometry
{
    public required IReadOnlyList<ChartPoint> Points { get; init; }
    public required string LinePath { get; init; }
    public required string AreaPath { get; init; }
    public double MinValue { get; init; }
    public double MaxValue { get; init; }
}

public readonly record struct BarRect(double X, double Y, double Width, double Height, double Value);

public sealed class CachedForecastPayload
{
    public required ForecastBundle Forecast { get; init; }
    public AirQualitySnapshot? AirQuality { get; init; }
    public required DateTimeOffset CachedAtUtc { get; init; }
    public WeatherDataSource Source { get; init; } = WeatherDataSource.OpenMeteo;
}
