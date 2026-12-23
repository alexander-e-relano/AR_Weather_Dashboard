using System.Globalization;
using System.Text;
using Weather.Core.Models;

namespace Weather.Core.Weather;

public static class ChartGeometry
{
    public static TemperatureChartGeometry BuildTemperatureCurve(
        IReadOnlyList<double> values,
        double width,
        double height,
        double padding = 8)
    {
        if (values.Count == 0)
        {
            return new TemperatureChartGeometry
            {
                Points = [],
                LinePath = string.Empty,
                AreaPath = string.Empty,
                MinValue = 0,
                MaxValue = 0
            };
        }

        var min = values.Min();
        var max = values.Max();
        if (Math.Abs(max - min) < 0.01)
        {
            min -= 1;
            max += 1;
        }

        var innerWidth = Math.Max(1, width - (padding * 2));
        var innerHeight = Math.Max(1, height - (padding * 2));
        var points = new List<ChartPoint>(values.Count);

        for (var i = 0; i < values.Count; i++)
        {
            var x = padding + (values.Count == 1 ? innerWidth / 2 : innerWidth * i / (values.Count - 1));
            var t = (values[i] - min) / (max - min);
            var y = padding + ((1 - t) * innerHeight);
            points.Add(new ChartPoint(Round(x), Round(y)));
        }

        var line = BuildSmoothPath(points);
        var area = BuildAreaPath(points, height - padding);

        return new TemperatureChartGeometry
        {
            Points = points,
            LinePath = line,
            AreaPath = area,
            MinValue = values.Min(),
            MaxValue = values.Max()
        };
    }

    public static IReadOnlyList<BarRect> BuildRainBars(
        IReadOnlyList<double> values,
        double width,
        double height,
        double padding = 6,
        double gap = 4,
        double maxValue = 100)
    {
        if (values.Count == 0)
        {
            return [];
        }

        var ceiling = Math.Max(maxValue, values.Max());
        if (ceiling <= 0)
        {
            ceiling = 1;
        }

        var innerWidth = Math.Max(1, width - (padding * 2));
        var innerHeight = Math.Max(1, height - (padding * 2));
        var slot = innerWidth / values.Count;
        var barWidth = Math.Max(2, slot - gap);
        var bars = new List<BarRect>(values.Count);

        for (var i = 0; i < values.Count; i++)
        {
            var value = Math.Max(0, values[i]);
            var barHeight = innerHeight * (value / ceiling);
            var x = padding + (slot * i) + ((slot - barWidth) / 2);
            var y = padding + (innerHeight - barHeight);
            bars.Add(new BarRect(Round(x), Round(y), Round(barWidth), Round(barHeight), value));
        }

        return bars;
    }

    public static double DaylightProgress(DateTimeOffset now, DateTimeOffset sunrise, DateTimeOffset sunset)
    {
        if (sunset <= sunrise)
        {
            return now >= sunrise ? 1 : 0;
        }

        if (now <= sunrise)
        {
            return 0;
        }

        if (now >= sunset)
        {
            return 1;
        }

        return (now - sunrise).TotalSeconds / (sunset - sunrise).TotalSeconds;
    }

    private static string BuildSmoothPath(IReadOnlyList<ChartPoint> points)
    {
        if (points.Count == 0)
        {
            return string.Empty;
        }

        var sb = new StringBuilder();
        sb.Append(CultureInfo.InvariantCulture, $"M {points[0].X} {points[0].Y}");
        for (var i = 1; i < points.Count; i++)
        {
            var prev = points[i - 1];
            var current = points[i];
            var cx = (prev.X + current.X) / 2;
            sb.Append(CultureInfo.InvariantCulture, $" C {cx} {prev.Y}, {cx} {current.Y}, {current.X} {current.Y}");
        }

        return sb.ToString();
    }

    private static string BuildAreaPath(IReadOnlyList<ChartPoint> points, double baseline)
    {
        if (points.Count == 0)
        {
            return string.Empty;
        }

        var line = BuildSmoothPath(points);
        var last = points[^1];
        var first = points[0];
        return string.Create(CultureInfo.InvariantCulture, $"{line} L {last.X} {baseline} L {first.X} {baseline} Z");
    }

    private static double Round(double value) => Math.Round(value, 2);
}
