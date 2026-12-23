namespace Weather.Core.Models;

public enum TemperatureUnit
{
    Celsius,
    Fahrenheit
}

public enum WindSpeedUnit
{
    KilometersPerHour,
    MetersPerSecond,
    MilesPerHour
}

public enum PrecipitationUnit
{
    Millimeters,
    Inches
}

public enum PressureUnit
{
    Hectopascals,
    InchesOfMercury
}

public enum DistanceUnit
{
    Kilometers,
    Miles
}

public enum ThemePreference
{
    Dark,
    Light,
    System
}

public sealed class UnitPreferences
{
    public TemperatureUnit Temperature { get; set; } = TemperatureUnit.Celsius;
    public WindSpeedUnit WindSpeed { get; set; } = WindSpeedUnit.KilometersPerHour;
    public PrecipitationUnit Precipitation { get; set; } = PrecipitationUnit.Millimeters;
    public PressureUnit Pressure { get; set; } = PressureUnit.Hectopascals;
    public DistanceUnit Distance { get; set; } = DistanceUnit.Kilometers;

    public static UnitPreferences Metric { get; } = new();

    public UnitPreferences Clone() => new()
    {
        Temperature = Temperature,
        WindSpeed = WindSpeed,
        Precipitation = Precipitation,
        Pressure = Pressure,
        Distance = Distance
    };
}
