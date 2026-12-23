using Weather.Core.Api;
using Weather.Core.Models;

namespace Weather.Core.Weather;

public static class RainViewerParser
{
    public static IReadOnlyList<RainViewerFrame> ParsePastFrames(RainViewerMapsResponse response)
    {
        var host = string.IsNullOrWhiteSpace(response.Host)
            ? "https://tilecache.rainviewer.com"
            : response.Host.TrimEnd('/');
        var past = response.Radar?.Past ?? [];
        return past
            .Where(frame => frame.Time > 0 && !string.IsNullOrWhiteSpace(frame.Path))
            .Select(frame => new RainViewerFrame
            {
                UnixTime = frame.Time,
                Path = frame.Path!,
                TileUrlTemplate = $"{host}{frame.Path}/256/{{z}}/{{x}}/{{y}}/2/1_1.png"
            })
            .ToList();
    }

    public static DateTimeOffset ToLocationTime(long unixTime, int utcOffsetSeconds) =>
        DateTimeOffset.FromUnixTimeSeconds(unixTime).ToOffset(TimeSpan.FromSeconds(utcOffsetSeconds));
}
