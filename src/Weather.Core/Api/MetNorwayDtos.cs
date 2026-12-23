using System.Text.Json.Serialization;

namespace Weather.Core.Api;

public sealed class MetNorwayForecastResponse
{
    [JsonPropertyName("properties")]
    public MetNorwayProperties? Properties { get; set; }
}

public sealed class MetNorwayProperties
{
    [JsonPropertyName("meta")]
    public MetNorwayMeta? Meta { get; set; }

    [JsonPropertyName("timeseries")]
    public List<MetNorwayTimeseries>? Timeseries { get; set; }
}

public sealed class MetNorwayMeta
{
    [JsonPropertyName("updated_at")]
    public string? UpdatedAt { get; set; }
}

public sealed class MetNorwayTimeseries
{
    [JsonPropertyName("time")]
    public string? Time { get; set; }

    [JsonPropertyName("data")]
    public MetNorwayData? Data { get; set; }
}

public sealed class MetNorwayData
{
    [JsonPropertyName("instant")]
    public MetNorwayInstant? Instant { get; set; }

    [JsonPropertyName("next_1_hours")]
    public MetNorwayPeriod? Next1Hours { get; set; }

    [JsonPropertyName("next_6_hours")]
    public MetNorwayPeriod? Next6Hours { get; set; }

    [JsonPropertyName("next_12_hours")]
    public MetNorwayPeriod? Next12Hours { get; set; }
}

public sealed class MetNorwayInstant
{
    [JsonPropertyName("details")]
    public MetNorwayInstantDetails? Details { get; set; }
}

public sealed class MetNorwayInstantDetails
{
    [JsonPropertyName("air_temperature")]
    public double? AirTemperature { get; set; }

    [JsonPropertyName("relative_humidity")]
    public double? RelativeHumidity { get; set; }

    [JsonPropertyName("air_pressure_at_sea_level")]
    public double? AirPressureAtSeaLevel { get; set; }

    [JsonPropertyName("wind_speed")]
    public double? WindSpeed { get; set; }

    [JsonPropertyName("wind_from_direction")]
    public double? WindFromDirection { get; set; }

    [JsonPropertyName("cloud_area_fraction")]
    public double? CloudAreaFraction { get; set; }
}

public sealed class MetNorwayPeriod
{
    [JsonPropertyName("summary")]
    public MetNorwaySummary? Summary { get; set; }

    [JsonPropertyName("details")]
    public MetNorwayPeriodDetails? Details { get; set; }
}

public sealed class MetNorwaySummary
{
    [JsonPropertyName("symbol_code")]
    public string? SymbolCode { get; set; }
}

public sealed class MetNorwayPeriodDetails
{
    [JsonPropertyName("precipitation_amount")]
    public double? PrecipitationAmount { get; set; }
}
