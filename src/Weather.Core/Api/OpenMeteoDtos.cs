using System.Text.Json.Serialization;

namespace Weather.Core.Api;

public sealed class OpenMeteoForecastResponse
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    [JsonPropertyName("utc_offset_seconds")]
    public int UtcOffsetSeconds { get; set; }

    [JsonPropertyName("current")]
    public OpenMeteoCurrentDto? Current { get; set; }

    [JsonPropertyName("hourly")]
    public OpenMeteoHourlyDto? Hourly { get; set; }

    [JsonPropertyName("daily")]
    public OpenMeteoDailyDto? Daily { get; set; }

    [JsonPropertyName("minutely_15")]
    public OpenMeteoMinutelyDto? Minutely15 { get; set; }
}

public sealed class OpenMeteoCurrentDto
{
    [JsonPropertyName("time")]
    public string? Time { get; set; }

    [JsonPropertyName("temperature_2m")]
    public double? Temperature2m { get; set; }

    [JsonPropertyName("apparent_temperature")]
    public double? ApparentTemperature { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public double? RelativeHumidity2m { get; set; }

    [JsonPropertyName("dew_point_2m")]
    public double? DewPoint2m { get; set; }

    [JsonPropertyName("surface_pressure")]
    public double? SurfacePressure { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double? WindSpeed10m { get; set; }

    [JsonPropertyName("wind_gusts_10m")]
    public double? WindGusts10m { get; set; }

    [JsonPropertyName("wind_direction_10m")]
    public double? WindDirection10m { get; set; }

    [JsonPropertyName("uv_index")]
    public double? UvIndex { get; set; }

    [JsonPropertyName("visibility")]
    public double? Visibility { get; set; }

    [JsonPropertyName("weather_code")]
    public double? WeatherCode { get; set; }

    [JsonPropertyName("is_day")]
    public double? IsDay { get; set; }

    [JsonPropertyName("precipitation")]
    public double? Precipitation { get; set; }

    [JsonPropertyName("cloud_cover")]
    public double? CloudCover { get; set; }
}

public sealed class OpenMeteoHourlyDto
{
    [JsonPropertyName("time")]
    public List<string>? Time { get; set; }

    [JsonPropertyName("temperature_2m")]
    public List<double?>? Temperature2m { get; set; }

    [JsonPropertyName("apparent_temperature")]
    public List<double?>? ApparentTemperature { get; set; }

    [JsonPropertyName("precipitation_probability")]
    public List<double?>? PrecipitationProbability { get; set; }

    [JsonPropertyName("precipitation")]
    public List<double?>? Precipitation { get; set; }

    [JsonPropertyName("weather_code")]
    public List<double?>? WeatherCode { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public List<double?>? WindSpeed10m { get; set; }

    [JsonPropertyName("wind_direction_10m")]
    public List<double?>? WindDirection10m { get; set; }

    [JsonPropertyName("is_day")]
    public List<double?>? IsDay { get; set; }

    [JsonPropertyName("uv_index")]
    public List<double?>? UvIndex { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public List<double?>? RelativeHumidity2m { get; set; }
}

public sealed class OpenMeteoDailyDto
{
    [JsonPropertyName("time")]
    public List<string>? Time { get; set; }

    [JsonPropertyName("weather_code")]
    public List<double?>? WeatherCode { get; set; }

    [JsonPropertyName("temperature_2m_max")]
    public List<double?>? Temperature2mMax { get; set; }

    [JsonPropertyName("temperature_2m_min")]
    public List<double?>? Temperature2mMin { get; set; }

    [JsonPropertyName("precipitation_probability_max")]
    public List<double?>? PrecipitationProbabilityMax { get; set; }

    [JsonPropertyName("precipitation_sum")]
    public List<double?>? PrecipitationSum { get; set; }

    [JsonPropertyName("sunrise")]
    public List<string>? Sunrise { get; set; }

    [JsonPropertyName("sunset")]
    public List<string>? Sunset { get; set; }

    [JsonPropertyName("uv_index_max")]
    public List<double?>? UvIndexMax { get; set; }

    [JsonPropertyName("wind_speed_10m_max")]
    public List<double?>? WindSpeed10mMax { get; set; }

    [JsonPropertyName("wind_gusts_10m_max")]
    public List<double?>? WindGusts10mMax { get; set; }

    [JsonPropertyName("wind_direction_10m_dominant")]
    public List<double?>? WindDirection10mDominant { get; set; }
}

public sealed class OpenMeteoMinutelyDto
{
    [JsonPropertyName("time")]
    public List<string>? Time { get; set; }

    [JsonPropertyName("precipitation")]
    public List<double?>? Precipitation { get; set; }

    [JsonPropertyName("weather_code")]
    public List<double?>? WeatherCode { get; set; }
}

public sealed class OpenMeteoAirQualityResponse
{
    [JsonPropertyName("current")]
    public OpenMeteoAirQualityCurrentDto? Current { get; set; }

    [JsonPropertyName("utc_offset_seconds")]
    public int UtcOffsetSeconds { get; set; }
}

public sealed class OpenMeteoAirQualityCurrentDto
{
    [JsonPropertyName("time")]
    public string? Time { get; set; }

    [JsonPropertyName("us_aqi")]
    public double? UsAqi { get; set; }

    [JsonPropertyName("pm2_5")]
    public double? Pm25 { get; set; }

    [JsonPropertyName("pm10")]
    public double? Pm10 { get; set; }
}

public sealed class OpenMeteoGeocodingResponse
{
    [JsonPropertyName("results")]
    public List<OpenMeteoGeocodingResultDto>? Results { get; set; }
}

public sealed class OpenMeteoGeocodingResultDto
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("admin1")]
    public string? Admin1 { get; set; }

    [JsonPropertyName("country")]
    public string? Country { get; set; }

    [JsonPropertyName("country_code")]
    public string? CountryCode { get; set; }

    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }
}
