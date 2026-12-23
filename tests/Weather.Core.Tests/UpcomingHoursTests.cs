using Weather.Core.Api;
using Weather.Core.Models;

namespace Weather.Core.Tests;

public class UpcomingHoursTests
{
    [Fact]
    public void UpcomingHours_IncludesCurrentHour_AndReturnsFortyEight()
    {
        var offset = TimeSpan.FromHours(8);
        var now = new DateTimeOffset(2026, 12, 23, 10, 58, 0, offset);
        var hourly = Enumerable.Range(0, 49)
            .Select(i => Point(new DateTimeOffset(2026, 12, 23, 10, 0, 0, offset).AddHours(i)))
            .ToList();

        var slice = OpenMeteoMapper.UpcomingHours(hourly, now, 48);

        Assert.Equal(48, slice.Count);
        Assert.Equal(new DateTimeOffset(2026, 12, 23, 10, 0, 0, offset), slice[0].Time);
        Assert.Equal(new DateTimeOffset(2026, 12, 25, 9, 0, 0, offset), slice[^1].Time);
    }

    [Fact]
    public void UpcomingHours_DropsHoursBeforeTheCurrentHour()
    {
        var offset = TimeSpan.FromHours(8);
        var now = new DateTimeOffset(2026, 12, 23, 10, 5, 0, offset);
        var hourly = new[]
        {
            Point(new DateTimeOffset(2026, 12, 23, 9, 0, 0, offset)),
            Point(new DateTimeOffset(2026, 12, 23, 10, 0, 0, offset)),
            Point(new DateTimeOffset(2026, 12, 23, 11, 0, 0, offset))
        };

        var slice = OpenMeteoMapper.UpcomingHours(hourly, now, 48);

        Assert.Equal(2, slice.Count);
        Assert.Equal(10, slice[0].Time.Hour);
    }

    private static HourlyPoint Point(DateTimeOffset time) => new()
    {
        Time = time,
        TemperatureC = 30,
        WeatherCode = 1,
        IsDay = true
    };
}
