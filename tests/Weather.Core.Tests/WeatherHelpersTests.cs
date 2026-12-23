using Weather.Core.Weather;

namespace Weather.Core.Tests;

public class WeatherHelpersTests
{
    [Theory]
    [InlineData(0, "N")]
    [InlineData(90, "E")]
    [InlineData(180, "S")]
    [InlineData(270, "W")]
    [InlineData(45, "NE")]
    [InlineData(360, "N")]
    public void CompassDirection_MapsDegrees(int degrees, string expected)
    {
        Assert.Equal(expected, WeatherHelpers.CompassDirection(degrees));
    }

    [Theory]
    [InlineData(1, "Low")]
    [InlineData(4, "Moderate")]
    [InlineData(7, "High")]
    [InlineData(9, "Very high")]
    [InlineData(11, "Extreme")]
    public void UvRiskBand_UsesWhoBreakpoints(double uv, string expected)
    {
        Assert.Equal(expected, WeatherHelpers.UvRiskBand(uv));
    }
}
