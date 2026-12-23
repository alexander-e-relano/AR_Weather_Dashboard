namespace Weather.Core.Models;

public enum WeatherMood
{
    Clear,
    PartlyCloudy,
    Overcast,
    Fog,
    Drizzle,
    Rain,
    Snow,
    Thunderstorm
}

public sealed record WeatherCondition(
    int Code,
    string Label,
    string IconKey,
    WeatherMood Mood,
    bool IsDay);
