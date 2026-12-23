using System.Globalization;
using System.Net.Http.Json;
using Weather.Core.Api;
using Weather.Core.Models;

namespace Weather.App.Clients;

public sealed class OpenMeteoWeatherClient(HttpClient http) : IWeatherClient
{
    public async Task<ForecastBundle> GetForecastAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        var lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
        var lon = longitude.ToString("F4", CultureInfo.InvariantCulture);
        var url =
            "https://api.open-meteo.com/v1/forecast" +
            $"?latitude={lat}&longitude={lon}" +
            "&current=temperature_2m,relative_humidity_2m,apparent_temperature,is_day,precipitation,weather_code,cloud_cover,surface_pressure,wind_speed_10m,wind_direction_10m,wind_gusts_10m,dew_point_2m,uv_index,visibility" +
            "&hourly=temperature_2m,relative_humidity_2m,apparent_temperature,precipitation_probability,precipitation,weather_code,wind_speed_10m,wind_direction_10m,uv_index,is_day" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max,precipitation_sum,sunrise,sunset,uv_index_max,wind_speed_10m_max,wind_gusts_10m_max,wind_direction_10m_dominant" +
            "&minutely_15=precipitation,weather_code" +
            "&forecast_days=10&forecast_hours=48&forecast_minutely_15=16" +
            "&timezone=auto";

        var response = await http.GetFromJsonAsync<OpenMeteoForecastResponse>(url, cancellationToken)
            ?? throw new InvalidOperationException("Open-Meteo returned an empty forecast.");
        return OpenMeteoMapper.ToForecast(response, DateTimeOffset.UtcNow);
    }
}
