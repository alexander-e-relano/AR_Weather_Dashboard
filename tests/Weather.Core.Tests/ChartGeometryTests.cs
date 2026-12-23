using Weather.Core.Weather;

namespace Weather.Core.Tests;

public class ChartGeometryTests
{
    [Fact]
    public void TemperatureCurve_ScalesMinToBottomAndMaxToTop()
    {
        var chart = ChartGeometry.BuildTemperatureCurve([10, 20, 30], width: 100, height: 50, padding: 5);

        Assert.Equal(3, chart.Points.Count);
        Assert.Equal(10, chart.MinValue);
        Assert.Equal(30, chart.MaxValue);
        Assert.True(chart.Points[0].Y > chart.Points[1].Y);
        Assert.True(chart.Points[1].Y > chart.Points[2].Y);
        Assert.Equal(5, chart.Points[0].X);
        Assert.Equal(95, chart.Points[2].X);
        Assert.StartsWith("M ", chart.LinePath);
        Assert.Contains("Z", chart.AreaPath);
    }

    [Fact]
    public void TemperatureCurve_FlatSeries_StillProducesVisibleSpan()
    {
        var chart = ChartGeometry.BuildTemperatureCurve([18, 18, 18], 120, 40);
        Assert.Equal(18, chart.MinValue);
        Assert.Equal(18, chart.MaxValue);
        Assert.All(chart.Points, p => Assert.InRange(p.Y, 0, 40));
        Assert.False(string.IsNullOrWhiteSpace(chart.LinePath));
    }

    [Fact]
    public void TemperatureCurve_Empty_ReturnsEmptyPaths()
    {
        var chart = ChartGeometry.BuildTemperatureCurve([], 100, 40);
        Assert.Empty(chart.Points);
        Assert.Equal(string.Empty, chart.LinePath);
    }

    [Fact]
    public void RainBars_ScaleAgainstCeiling()
    {
        var bars = ChartGeometry.BuildRainBars([0, 50, 100], width: 120, height: 60, padding: 0, gap: 0, maxValue: 100);
        Assert.Equal(3, bars.Count);
        Assert.Equal(0, bars[0].Height);
        Assert.Equal(30, bars[1].Height, 1);
        Assert.Equal(60, bars[2].Height, 1);
        Assert.True(bars[2].Y < bars[1].Y);
    }

    [Fact]
    public void RainBars_ZeroSeries_HaveZeroHeight()
    {
        var bars = ChartGeometry.BuildRainBars([0, 0, 0, 0], 80, 40, maxValue: 1);
        Assert.All(bars, b => Assert.Equal(0, b.Height));
    }

    [Fact]
    public void DaylightProgress_ClampsAndInterpolates()
    {
        var sunrise = new DateTimeOffset(2026, 12, 23, 6, 0, 0, TimeSpan.FromHours(8));
        var sunset = sunrise.AddHours(12);
        Assert.Equal(0, ChartGeometry.DaylightProgress(sunrise.AddHours(-1), sunrise, sunset));
        Assert.Equal(1, ChartGeometry.DaylightProgress(sunset.AddHours(1), sunrise, sunset));
        Assert.Equal(0.5, ChartGeometry.DaylightProgress(sunrise.AddHours(6), sunrise, sunset), 5);
    }
}
