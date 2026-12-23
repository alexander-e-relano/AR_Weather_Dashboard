using System.Globalization;
using Weather.Core.Models;

namespace Weather.Core.Weather;

public static class UnitConverter
{
    public static double CelsiusToFahrenheit(double celsius) => (celsius * 9.0 / 5.0) + 32.0;

    public static double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32.0) * 5.0 / 9.0;

    public static double KmhToMs(double kmh) => kmh / 3.6;

    public static double KmhToMph(double kmh) => kmh * 0.621371192237334;

    public static double MmToInches(double mm) => mm / 25.4;

    public static double HpaToInHg(double hpa) => hpa * 0.0295299830714;

    public static double KmToMiles(double km) => km * 0.621371192237334;

    public static double MetersToKm(double meters) => meters / 1000.0;

    public static double ConvertTemperature(double celsius, TemperatureUnit unit) =>
        unit == TemperatureUnit.Fahrenheit ? CelsiusToFahrenheit(celsius) : celsius;

    public static double ConvertWind(double kmh, WindSpeedUnit unit) => unit switch
    {
        WindSpeedUnit.MetersPerSecond => KmhToMs(kmh),
        WindSpeedUnit.MilesPerHour => KmhToMph(kmh),
        _ => kmh
    };

    public static double ConvertPrecipitation(double mm, PrecipitationUnit unit) =>
        unit == PrecipitationUnit.Inches ? MmToInches(mm) : mm;

    public static double ConvertPressure(double hpa, PressureUnit unit) =>
        unit == PressureUnit.InchesOfMercury ? HpaToInHg(hpa) : hpa;

    public static double ConvertDistanceKm(double km, DistanceUnit unit) =>
        unit == DistanceUnit.Miles ? KmToMiles(km) : km;

    public static string TemperatureSuffix(TemperatureUnit unit) =>
        unit == TemperatureUnit.Fahrenheit ? "°F" : "°C";

    public static string WindSuffix(WindSpeedUnit unit) => unit switch
    {
        WindSpeedUnit.MetersPerSecond => "m/s",
        WindSpeedUnit.MilesPerHour => "mph",
        _ => "km/h"
    };

    public static string PrecipitationSuffix(PrecipitationUnit unit) =>
        unit == PrecipitationUnit.Inches ? "in" : "mm";

    public static string PressureSuffix(PressureUnit unit) =>
        unit == PressureUnit.InchesOfMercury ? "inHg" : "hPa";

    public static string DistanceSuffix(DistanceUnit unit) =>
        unit == DistanceUnit.Miles ? "mi" : "km";

    public static string FormatTemperature(double celsius, TemperatureUnit unit, int decimals = 0)
    {
        var value = ConvertTemperature(celsius, unit);
        return $"{FormatNumber(value, decimals)}{TemperatureSuffix(unit)}";
    }

    public static string FormatWind(double kmh, WindSpeedUnit unit, int decimals = 0)
    {
        var value = ConvertWind(kmh, unit);
        var digits = unit == WindSpeedUnit.MetersPerSecond ? Math.Max(decimals, 1) : decimals;
        return $"{FormatNumber(value, digits)} {WindSuffix(unit)}";
    }

    public static string FormatPrecipitation(double mm, PrecipitationUnit unit)
    {
        var value = ConvertPrecipitation(mm, unit);
        var digits = unit == PrecipitationUnit.Inches ? 2 : (value >= 10 ? 0 : 1);
        return $"{FormatNumber(value, digits)} {PrecipitationSuffix(unit)}";
    }

    public static string FormatPressure(double hpa, PressureUnit unit)
    {
        var value = ConvertPressure(hpa, unit);
        var digits = unit == PressureUnit.InchesOfMercury ? 2 : 0;
        return $"{FormatNumber(value, digits)} {PressureSuffix(unit)}";
    }

    public static string FormatVisibility(double meters, DistanceUnit unit)
    {
        var km = MetersToKm(meters);
        var value = ConvertDistanceKm(km, unit);
        var digits = value >= 10 ? 0 : 1;
        return $"{FormatNumber(value, digits)} {DistanceSuffix(unit)}";
    }

    public static string FormatNumber(double value, int decimals) =>
        value.ToString($"F{decimals}", CultureInfo.InvariantCulture);
}
