using System.Text.Json.Serialization;

namespace Weather.Core.Api;

public sealed class RainViewerMapsResponse
{
    [JsonPropertyName("host")]
    public string? Host { get; set; }

    [JsonPropertyName("radar")]
    public RainViewerRadarDto? Radar { get; set; }
}

public sealed class RainViewerRadarDto
{
    [JsonPropertyName("past")]
    public List<RainViewerFrameDto>? Past { get; set; }

    [JsonPropertyName("nowcast")]
    public List<RainViewerFrameDto>? Nowcast { get; set; }
}

public sealed class RainViewerFrameDto
{
    [JsonPropertyName("time")]
    public long Time { get; set; }

    [JsonPropertyName("path")]
    public string? Path { get; set; }
}
