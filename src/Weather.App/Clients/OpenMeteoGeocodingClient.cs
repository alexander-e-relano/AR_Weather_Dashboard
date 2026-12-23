using System.Net.Http.Json;
using Weather.Core.Api;
using Weather.Core.Models;

namespace Weather.App.Clients;

public sealed class OpenMeteoGeocodingClient(HttpClient http) : IGeocodingClient
{
    public async Task<IReadOnlyList<GeocodingResult>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
        {
            return [];
        }

        var url =
            "https://geocoding-api.open-meteo.com/v1/search" +
            $"?name={Uri.EscapeDataString(query.Trim())}&count=8&language=en&format=json";

        var response = await http.GetFromJsonAsync<OpenMeteoGeocodingResponse>(url, cancellationToken);
        return response is null ? [] : OpenMeteoMapper.ToGeocoding(response);
    }
}
