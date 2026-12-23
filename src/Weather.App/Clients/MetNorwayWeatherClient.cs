using System.Globalization;
using System.Net.Http.Json;
using Weather.Core.Api;
using Weather.Core.Models;

namespace Weather.App.Clients;

public sealed class MetNorwayWeatherClient(HttpClient http) : IWeatherClient
{
    public async Task<ForecastBundle> GetForecastAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        var lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
        var lon = longitude.ToString("F4", CultureInfo.InvariantCulture);
        var url = $"https://api.met.no/weatherapi/locationforecast/2.0/compact?lat={lat}&lon={lon}";
        var response = await http.GetFromJsonAsync<MetNorwayForecastResponse>(url, cancellationToken)
            ?? throw new InvalidOperationException("MET Norway returned an empty forecast.");
        return MetNorwayMapper.ToForecast(response, latitude, longitude, timezone: null, DateTimeOffset.UtcNow);
    }

    public async Task<ForecastBundle> GetForecastAsync(
        double latitude,
        double longitude,
        string? timezone,
        CancellationToken cancellationToken = default)
    {
        var lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
        var lon = longitude.ToString("F4", CultureInfo.InvariantCulture);
        var url = $"https://api.met.no/weatherapi/locationforecast/2.0/compact?lat={lat}&lon={lon}";
        var response = await http.GetFromJsonAsync<MetNorwayForecastResponse>(url, cancellationToken)
            ?? throw new InvalidOperationException("MET Norway returned an empty forecast.");
        return MetNorwayMapper.ToForecast(response, latitude, longitude, timezone, DateTimeOffset.UtcNow);
    }
}
