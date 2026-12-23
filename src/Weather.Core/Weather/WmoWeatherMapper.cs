using Weather.Core.Models;

namespace Weather.Core.Weather;

public static class WmoWeatherMapper
{
    public static WeatherCondition Map(int code, bool isDay)
    {
        var (label, icon, mood) = code switch
        {
            0 => ("Clear sky", isDay ? "clear-day" : "clear-night", WeatherMood.Clear),
            1 => ("Mainly clear", isDay ? "mainly-clear-day" : "mainly-clear-night", WeatherMood.Clear),
            2 => ("Partly cloudy", isDay ? "partly-cloudy-day" : "partly-cloudy-night", WeatherMood.PartlyCloudy),
            3 => ("Overcast", "overcast", WeatherMood.Overcast),
            45 => ("Fog", "fog", WeatherMood.Fog),
            48 => ("Depositing rime fog", "fog", WeatherMood.Fog),
            51 => ("Light drizzle", "drizzle", WeatherMood.Drizzle),
            53 => ("Moderate drizzle", "drizzle", WeatherMood.Drizzle),
            55 => ("Dense drizzle", "drizzle", WeatherMood.Drizzle),
            56 => ("Light freezing drizzle", "sleet", WeatherMood.Drizzle),
            57 => ("Dense freezing drizzle", "sleet", WeatherMood.Drizzle),
            61 => ("Slight rain", "rain", WeatherMood.Rain),
            63 => ("Moderate rain", "rain", WeatherMood.Rain),
            65 => ("Heavy rain", "heavy-rain", WeatherMood.Rain),
            66 => ("Light freezing rain", "sleet", WeatherMood.Rain),
            67 => ("Heavy freezing rain", "sleet", WeatherMood.Rain),
            71 => ("Slight snowfall", "snow", WeatherMood.Snow),
            73 => ("Moderate snowfall", "snow", WeatherMood.Snow),
            75 => ("Heavy snowfall", "heavy-snow", WeatherMood.Snow),
            77 => ("Snow grains", "snow", WeatherMood.Snow),
            80 => ("Slight rain showers", "showers", WeatherMood.Rain),
            81 => ("Moderate rain showers", "showers", WeatherMood.Rain),
            82 => ("Violent rain showers", "heavy-rain", WeatherMood.Rain),
            85 => ("Slight snow showers", "snow", WeatherMood.Snow),
            86 => ("Heavy snow showers", "heavy-snow", WeatherMood.Snow),
            95 => ("Thunderstorm", "thunderstorm", WeatherMood.Thunderstorm),
            96 => ("Thunderstorm with slight hail", "thunderstorm", WeatherMood.Thunderstorm),
            97 => ("Heavy thunderstorm", "thunderstorm", WeatherMood.Thunderstorm),
            99 => ("Thunderstorm with heavy hail", "thunderstorm", WeatherMood.Thunderstorm),
            _ => ("Unknown conditions", isDay ? "partly-cloudy-day" : "partly-cloudy-night", WeatherMood.PartlyCloudy)
        };

        return new WeatherCondition(code, label, icon, mood, isDay);
    }

    public static string GradientClass(WeatherMood mood, bool isDay) =>
        (mood, isDay) switch
        {
            (WeatherMood.Clear, true) => "hero-clear-day",
            (WeatherMood.Clear, false) => "hero-clear-night",
            (WeatherMood.PartlyCloudy, true) => "hero-partly-day",
            (WeatherMood.PartlyCloudy, false) => "hero-partly-night",
            (WeatherMood.Overcast, true) => "hero-overcast-day",
            (WeatherMood.Overcast, false) => "hero-overcast-night",
            (WeatherMood.Fog, _) => "hero-fog",
            (WeatherMood.Drizzle, true) => "hero-rain-day",
            (WeatherMood.Drizzle, false) => "hero-rain-night",
            (WeatherMood.Rain, true) => "hero-rain-day",
            (WeatherMood.Rain, false) => "hero-rain-night",
            (WeatherMood.Snow, true) => "hero-snow-day",
            (WeatherMood.Snow, false) => "hero-snow-night",
            (WeatherMood.Thunderstorm, _) => "hero-storm",
            _ => isDay ? "hero-partly-day" : "hero-partly-night"
        };
}
