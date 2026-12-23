using Weather.Core.Models;
using Weather.Core.Weather;

namespace Weather.Core.Tests;

public class WmoWeatherMapperTests
{
    [Theory]
    [InlineData(0, true, "Clear sky", "clear-day", WeatherMood.Clear)]
    [InlineData(0, false, "Clear sky", "clear-night", WeatherMood.Clear)]
    [InlineData(1, true, "Mainly clear", "mainly-clear-day", WeatherMood.Clear)]
    [InlineData(2, false, "Partly cloudy", "partly-cloudy-night", WeatherMood.PartlyCloudy)]
    [InlineData(3, true, "Overcast", "overcast", WeatherMood.Overcast)]
    [InlineData(45, true, "Fog", "fog", WeatherMood.Fog)]
    [InlineData(48, false, "Depositing rime fog", "fog", WeatherMood.Fog)]
    [InlineData(51, true, "Light drizzle", "drizzle", WeatherMood.Drizzle)]
    [InlineData(61, true, "Slight rain", "rain", WeatherMood.Rain)]
    [InlineData(65, true, "Heavy rain", "heavy-rain", WeatherMood.Rain)]
    [InlineData(71, false, "Slight snowfall", "snow", WeatherMood.Snow)]
    [InlineData(80, true, "Slight rain showers", "showers", WeatherMood.Rain)]
    [InlineData(95, true, "Thunderstorm", "thunderstorm", WeatherMood.Thunderstorm)]
    [InlineData(99, false, "Thunderstorm with heavy hail", "thunderstorm", WeatherMood.Thunderstorm)]
    public void Map_KnownCodes_ReturnsExpectedCondition(int code, bool isDay, string label, string icon, WeatherMood mood)
    {
        var condition = WmoWeatherMapper.Map(code, isDay);

        Assert.Equal(code, condition.Code);
        Assert.Equal(label, condition.Label);
        Assert.Equal(icon, condition.IconKey);
        Assert.Equal(mood, condition.Mood);
        Assert.Equal(isDay, condition.IsDay);
    }

    [Fact]
    public void Map_UnknownCode_FallsBackWithoutThrowing()
    {
        var condition = WmoWeatherMapper.Map(1234, true);
        Assert.Equal("Unknown conditions", condition.Label);
        Assert.Equal("partly-cloudy-day", condition.IconKey);
    }

    [Theory]
    [InlineData(WeatherMood.Clear, true, "hero-clear-day")]
    [InlineData(WeatherMood.Clear, false, "hero-clear-night")]
    [InlineData(WeatherMood.Rain, true, "hero-rain-day")]
    [InlineData(WeatherMood.Thunderstorm, false, "hero-storm")]
    [InlineData(WeatherMood.Snow, false, "hero-snow-night")]
    public void GradientClass_IsMoodAndDayAware(WeatherMood mood, bool isDay, string expected)
    {
        Assert.Equal(expected, WmoWeatherMapper.GradientClass(mood, isDay));
    }
}
