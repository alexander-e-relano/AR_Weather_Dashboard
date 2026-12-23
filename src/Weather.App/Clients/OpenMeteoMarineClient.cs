using System.Globalization;
using System.Net.Http.Json;
using Weather.Core.Api;
using Weather.Core.Models;

namespace Weather.App.Clients;

public sealed class OpenMeteoMarineClient(HttpClient http) : IMarineClient
{
    private static readonly (double Lat, double Lon)[] NearbyOffsets =
    [
        (0, 0), (0.25, 0), (-0.25, 0), (0, 0.25), (0, -0.25),
        (0.35, 0.35), (0.35, -0.35), (-0.35, 0.35), (-0.35, -0.35)
    ];

    public async Task<MarineSnapshot> GetMarineAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        foreach (var offset in NearbyOffsets)
        {
            var snapshot = await FetchAsync(latitude + offset.Lat, longitude + offset.Lon, cancellationToken);
            if (snapshot.IsAvailable)
            {
                return snapshot;
            }
        }

        return new MarineSnapshot { IsAvailable = false };
    }

    private async Task<MarineSnapshot> FetchAsync(double latitude, double longitude, CancellationToken cancellationToken)
    {
        var lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
        var lon = longitude.ToString("F4", CultureInfo.InvariantCulture);
        var url =
            "https://marine-api.open-meteo.com/v1/marine" +
            $"?latitude={lat}&longitude={lon}" +
            "&current=wave_height,wave_direction,wave_period,swell_wave_height,swell_wave_direction,swell_wave_period" +
            "&daily=wave_height_max,wave_direction_dominant,wave_period_max" +
            "&forecast_days=5&timezone=auto";

        var response = await http.GetFromJsonAsync<OpenMeteoMarineResponse>(url, cancellationToken);
        return response is null ? new MarineSnapshot { IsAvailable = false } : HistoricalMarineMapper.ToMarine(response);
    }
}
