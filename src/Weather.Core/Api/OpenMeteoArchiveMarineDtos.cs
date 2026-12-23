using System.Text.Json.Serialization;

namespace Weather.Core.Api;

public sealed class OpenMeteoArchiveResponse
{
    [JsonPropertyName("daily")]
    public OpenMeteoArchiveDailyDto? Daily { get; set; }
}

public sealed class OpenMeteoArchiveDailyDto
{
    [JsonPropertyName("time")]
    public List<string>? Time { get; set; }

    [JsonPropertyName("temperature_2m_max")]
    public List<double?>? Temperature2mMax { get; set; }

    [JsonPropertyName("temperature_2m_min")]
    public List<double?>? Temperature2mMin { get; set; }

    [JsonPropertyName("temperature_2m_mean")]
    public List<double?>? Temperature2mMean { get; set; }

    [JsonPropertyName("precipitation_sum")]
    public List<double?>? PrecipitationSum { get; set; }
}

public sealed class OpenMeteoMarineResponse
{
    [JsonPropertyName("utc_offset_seconds")]
    public int UtcOffsetSeconds { get; set; }

    [JsonPropertyName("current")]
    public OpenMeteoMarineCurrentDto? Current { get; set; }

    [JsonPropertyName("daily")]
    public OpenMeteoMarineDailyDto? Daily { get; set; }
}

public sealed class OpenMeteoMarineCurrentDto
{
    [JsonPropertyName("time")]
    public string? Time { get; set; }

    [JsonPropertyName("wave_height")]
    public double? WaveHeight { get; set; }

    [JsonPropertyName("wave_direction")]
    public double? WaveDirection { get; set; }

    [JsonPropertyName("wave_period")]
    public double? WavePeriod { get; set; }

    [JsonPropertyName("swell_wave_height")]
    public double? SwellWaveHeight { get; set; }

    [JsonPropertyName("swell_wave_direction")]
    public double? SwellWaveDirection { get; set; }
}

public sealed class OpenMeteoMarineDailyDto
{
    [JsonPropertyName("time")]
    public List<string>? Time { get; set; }

    [JsonPropertyName("wave_height_max")]
    public List<double?>? WaveHeightMax { get; set; }

    [JsonPropertyName("wave_direction_dominant")]
    public List<double?>? WaveDirectionDominant { get; set; }

    [JsonPropertyName("wave_period_max")]
    public List<double?>? WavePeriodMax { get; set; }
}
