using Weather.Core.Models;

namespace Weather.Core.Weather;

public static class HistoricalComparisonCalculator
{
    public static HistoricalDayStats Average(IReadOnlyList<HistoricalDayStats> days, DateOnly labelDate)
    {
        if (days.Count == 0)
        {
            throw new InvalidOperationException("Cannot average an empty historical set.");
        }

        return new HistoricalDayStats
        {
            Date = labelDate,
            HighC = days.Average(d => d.HighC),
            LowC = days.Average(d => d.LowC),
            MeanC = days.Average(d => d.MeanC),
            PrecipitationMm = days.Average(d => d.PrecipitationMm)
        };
    }

    public static double Delta(double current, double baseline) => current - baseline;

    public static string FormatDelta(double currentC, double baselineC, TemperatureUnit unit)
    {
        var current = UnitConverter.ConvertTemperature(currentC, unit);
        var baseline = UnitConverter.ConvertTemperature(baselineC, unit);
        var delta = current - baseline;
        var sign = delta > 0 ? "+" : string.Empty;
        return $"{sign}{UnitConverter.FormatNumber(delta, 1)}{UnitConverter.TemperatureSuffix(unit)}";
    }

    public static string FormatPrecipDelta(double currentMm, double baselineMm, PrecipitationUnit unit)
    {
        var current = UnitConverter.ConvertPrecipitation(currentMm, unit);
        var baseline = UnitConverter.ConvertPrecipitation(baselineMm, unit);
        var delta = current - baseline;
        var sign = delta > 0 ? "+" : string.Empty;
        var digits = unit == PrecipitationUnit.Inches ? 2 : 1;
        return $"{sign}{UnitConverter.FormatNumber(delta, digits)} {UnitConverter.PrecipitationSuffix(unit)}";
    }
}
