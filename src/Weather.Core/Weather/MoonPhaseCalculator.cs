using Weather.Core.Models;

namespace Weather.Core.Weather;

public static class MoonPhaseCalculator
{
    // Reference new moon: 2000-01-06 18:14 UTC. Synodic month ≈ 29.530588853 days.
    private static readonly DateTime KnownNewMoonUtc = new(2000, 1, 6, 18, 14, 0, DateTimeKind.Utc);
    public const double SynodicMonthDays = 29.530588853;

    public static MoonInfo Calculate(DateTime utc)
    {
        var instant = utc.Kind == DateTimeKind.Utc ? utc : utc.ToUniversalTime();
        var days = (instant - KnownNewMoonUtc).TotalDays;
        var age = days % SynodicMonthDays;
        if (age < 0)
        {
            age += SynodicMonthDays;
        }

        var phase = age / SynodicMonthDays;
        var illumination = (1.0 - Math.Cos(2.0 * Math.PI * phase)) / 2.0;
        return new MoonInfo(phase, illumination, NameForPhase(phase), age);
    }

    public static MoonInfo Calculate(DateTimeOffset instant) => Calculate(instant.UtcDateTime);

    public static string NameForPhase(double phase)
    {
        var p = phase - Math.Floor(phase);
        return p switch
        {
            < 0.03 or >= 0.97 => "New moon",
            < 0.22 => "Waxing crescent",
            < 0.28 => "First quarter",
            < 0.47 => "Waxing gibbous",
            < 0.53 => "Full moon",
            < 0.72 => "Waning gibbous",
            < 0.78 => "Last quarter",
            _ => "Waning crescent"
        };
    }
}
