using Weather.Core.Models;

namespace Weather.Core.Weather;

public static class WeatherBackgroundClassifier
{
    public static WeatherBackgroundKind Classify(int weatherCode, bool isDay)
    {
        var mood = WmoWeatherMapper.Map(weatherCode, isDay).Mood;
        return Classify(mood, isDay);
    }

    public static WeatherBackgroundKind Classify(WeatherMood mood, bool isDay) =>
        mood switch
        {
            WeatherMood.Clear when isDay => WeatherBackgroundKind.ClearDay,
            WeatherMood.Clear => WeatherBackgroundKind.ClearNight,
            WeatherMood.PartlyCloudy or WeatherMood.Overcast => WeatherBackgroundKind.Cloudy,
            WeatherMood.Fog => WeatherBackgroundKind.Fog,
            WeatherMood.Drizzle or WeatherMood.Rain => WeatherBackgroundKind.Rain,
            WeatherMood.Thunderstorm => WeatherBackgroundKind.Thunderstorm,
            WeatherMood.Snow => WeatherBackgroundKind.Snow,
            _ => isDay ? WeatherBackgroundKind.ClearDay : WeatherBackgroundKind.ClearNight
        };

    public static string CssClass(WeatherBackgroundKind kind) => kind switch
    {
        WeatherBackgroundKind.ClearDay => "wx-clear-day",
        WeatherBackgroundKind.ClearNight => "wx-clear-night",
        WeatherBackgroundKind.Cloudy => "wx-cloudy",
        WeatherBackgroundKind.Rain => "wx-rain",
        WeatherBackgroundKind.Thunderstorm => "wx-storm",
        WeatherBackgroundKind.Snow => "wx-snow",
        WeatherBackgroundKind.Fog => "wx-fog",
        _ => "wx-cloudy"
    };
}
