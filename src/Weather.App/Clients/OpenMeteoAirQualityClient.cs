using System.Globalization;
using System.Net.Http.Json;
using Weather.Core.Api;
using Weather.Core.Models;

namespace Weather.App.Clients;

public sealed class OpenMeteoAirQualityClient(HttpClient http) : IAirQualityClient
{
    public async Task<AirQualitySnapshot> GetAirQualityAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        var lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
        var lon = longitude.ToString("F4", CultureInfo.InvariantCulture);
        var url =
            "https://air-quality-api.open-meteo.com/v1/air-quality" +
            $"?latitude={lat}&longitude={lon}" +
            "&current=us_aqi,pm2_5,pm10&timezone=auto";

        var response = await http.GetFromJsonAsync<OpenMeteoAirQualityResponse>(url, cancellationToken)
            ?? throw new InvalidOperationException("Open-Meteo returned an empty air quality payload.");
        return OpenMeteoMapper.ToAirQuality(response, DateTimeOffset.UtcNow);
    }
}
