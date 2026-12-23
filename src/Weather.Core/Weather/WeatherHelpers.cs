namespace Weather.Core.Weather;

public static class WeatherHelpers
{
    private static readonly string[] Compass =
    [
        "N", "NNE", "NE", "ENE", "E", "ESE", "SE", "SSE",
        "S", "SSW", "SW", "WSW", "W", "WNW", "NW", "NNW"
    ];

    public static string CompassDirection(int degrees)
    {
        var normalized = ((degrees % 360) + 360) % 360;
        var index = (int)Math.Round(normalized / 22.5) % 16;
        return Compass[index];
    }

    public static string UvRiskBand(double uvIndex) => uvIndex switch
    {
        < 3 => "Low",
        < 6 => "Moderate",
        < 8 => "High",
        < 11 => "Very high",
        _ => "Extreme"
    };

    public static string UvCssClass(double uvIndex) => uvIndex switch
    {
        < 3 => "uv-low",
        < 6 => "uv-moderate",
        < 8 => "uv-high",
        < 11 => "uv-very-high",
        _ => "uv-extreme"
    };

    public static DateTimeOffset ToLocationTime(DateTimeOffset utc, int utcOffsetSeconds) =>
        utc.ToOffset(TimeSpan.FromSeconds(utcOffsetSeconds));

    public static string FormatLocalTime(DateTimeOffset time) =>
        time.ToString("h:mm tt", System.Globalization.CultureInfo.InvariantCulture);

    public static string FormatHourLabel(DateTimeOffset time) =>
        time.ToString("h tt", System.Globalization.CultureInfo.InvariantCulture);

    public static string FormatDayName(DateOnly date, DateOnly today)
    {
        if (date == today)
        {
            return "Today";
        }

        if (date == today.AddDays(1))
        {
            return "Tomorrow";
        }

        return date.ToString("ddd", System.Globalization.CultureInfo.InvariantCulture);
    }
}
