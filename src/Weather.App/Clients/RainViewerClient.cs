using System.Net.Http.Json;
using Weather.Core.Api;
using Weather.Core.Models;
using Weather.Core.Weather;

namespace Weather.App.Clients;

public sealed class RainViewerClient(HttpClient http) : IRadarClient
{
    public async Task<IReadOnlyList<RainViewerFrame>> GetPastFramesAsync(CancellationToken cancellationToken = default)
    {
        var response = await http.GetFromJsonAsync<RainViewerMapsResponse>(
            "https://api.rainviewer.com/public/weather-maps.json",
            cancellationToken);
        return response is null ? [] : RainViewerParser.ParsePastFrames(response);
    }
}
