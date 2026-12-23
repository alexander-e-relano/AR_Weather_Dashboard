using Weather.Core.Models;
using Weather.Core.Weather;

namespace Weather.Core.Tests;

public class UnitConverterTests
{
    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(-40, -40)]
    [InlineData(25, 77)]
    public void CelsiusToFahrenheit_ConvertsKnownValues(double c, double f)
    {
        Assert.Equal(f, UnitConverter.CelsiusToFahrenheit(c), 5);
        Assert.Equal(c, UnitConverter.FahrenheitToCelsius(f), 5);
    }

    [Fact]
    public void WindConversions_MatchStandardFactors()
    {
        Assert.Equal(10, UnitConverter.KmhToMs(36), 5);
        Assert.Equal(62.1371192237334, UnitConverter.KmhToMph(100), 5);
    }

    [Fact]
    public void PrecipitationPressureAndDistance_Convert()
    {
        Assert.Equal(1, UnitConverter.MmToInches(25.4), 5);
        Assert.Equal(29.5299830714, UnitConverter.HpaToInHg(1000), 5);
        Assert.Equal(62.1371192237334, UnitConverter.KmToMiles(100), 5);
    }

    [Fact]
    public void Formatters_UseSelectedUnits()
    {
        Assert.Equal("25°C", UnitConverter.FormatTemperature(25, TemperatureUnit.Celsius));
        Assert.Equal("77°F", UnitConverter.FormatTemperature(25, TemperatureUnit.Fahrenheit));
        Assert.Equal("10 km/h", UnitConverter.FormatWind(10, WindSpeedUnit.KilometersPerHour));
        Assert.Equal("2.8 m/s", UnitConverter.FormatWind(10, WindSpeedUnit.MetersPerSecond));
        Assert.Equal("6 mph", UnitConverter.FormatWind(10, WindSpeedUnit.MilesPerHour));
        Assert.Equal("1.5 mm", UnitConverter.FormatPrecipitation(1.5, PrecipitationUnit.Millimeters));
        Assert.Equal("0.06 in", UnitConverter.FormatPrecipitation(1.524, PrecipitationUnit.Inches));
        Assert.Equal("1013 hPa", UnitConverter.FormatPressure(1013.2, PressureUnit.Hectopascals));
        Assert.Equal("29.92 inHg", UnitConverter.FormatPressure(1013.25, PressureUnit.InchesOfMercury));
        Assert.Equal("10 km", UnitConverter.FormatVisibility(10000, DistanceUnit.Kilometers));
        Assert.Equal("6.2 mi", UnitConverter.FormatVisibility(10000, DistanceUnit.Miles));
    }
}
