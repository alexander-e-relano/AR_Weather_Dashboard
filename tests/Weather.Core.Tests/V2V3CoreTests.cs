using Weather.Core.Api;
using Weather.Core.Models;
using Weather.Core.Weather;

namespace Weather.Core.Tests;

public class WeatherBackgroundClassifierTests
{
    [Theory]
    [InlineData(0, true, WeatherBackgroundKind.ClearDay)]
    [InlineData(0, false, WeatherBackgroundKind.ClearNight)]
    [InlineData(2, true, WeatherBackgroundKind.Cloudy)]
    [InlineData(3, false, WeatherBackgroundKind.Cloudy)]
    [InlineData(45, true, WeatherBackgroundKind.Fog)]
    [InlineData(61, true, WeatherBackgroundKind.Rain)]
    [InlineData(51, false, WeatherBackgroundKind.Rain)]
    [InlineData(95, true, WeatherBackgroundKind.Thunderstorm)]
    [InlineData(71, false, WeatherBackgroundKind.Snow)]
    public void Classify_MapsConditionAndDayNight(int code, bool isDay, WeatherBackgroundKind expected)
    {
        Assert.Equal(expected, WeatherBackgroundClassifier.Classify(code, isDay));
    }

    [Fact]
    public void CssClass_IsStable()
    {
        Assert.Equal("wx-clear-night", WeatherBackgroundClassifier.CssClass(WeatherBackgroundKind.ClearNight));
        Assert.Equal("wx-storm", WeatherBackgroundClassifier.CssClass(WeatherBackgroundKind.Thunderstorm));
    }
}

public class RainViewerParserTests
{
    [Fact]
    public void ParsePastFrames_BuildsTileTemplates()
    {
        var response = new RainViewerMapsResponse
        {
            Host = "https://tilecache.rainviewer.com",
            Radar = new RainViewerRadarDto
            {
                Past =
                [
                    new RainViewerFrameDto { Time = 1797993600, Path = "/v2/radar/abc" },
                    new RainViewerFrameDto { Time = 0, Path = "/skip" }
                ]
            }
        };

        var frames = RainViewerParser.ParsePastFrames(response);
        Assert.Single(frames);
        Assert.Equal(1797993600, frames[0].UnixTime);
        Assert.Equal("https://tilecache.rainviewer.com/v2/radar/abc/256/{z}/{x}/{y}/2/1_1.png", frames[0].TileUrlTemplate);
    }

    [Fact]
    public void ToLocationTime_AppliesOffset()
    {
        var local = RainViewerParser.ToLocationTime(1797993600, 8 * 3600);
        Assert.Equal(TimeSpan.FromHours(8), local.Offset);
    }
}

public class MetNorwayMapperTests
{
    [Fact]
    public void ToForecast_MapsInstantAndSymbol()
    {
        var response = Sample();
        var forecast = MetNorwayMapper.ToForecast(response, 14.5995, 120.9842, "Asia/Manila", DateTimeOffset.UtcNow);

        Assert.Equal(30.8, forecast.Current.TemperatureC);
        Assert.Equal(1, forecast.Current.WeatherCode);
        Assert.True(forecast.Current.IsDay);
        Assert.Equal(4.3 * 3.6, forecast.Current.WindSpeedKmh, 5);
        Assert.NotEmpty(forecast.Hourly);
        Assert.NotEmpty(forecast.Daily);
        Assert.Equal(8, forecast.Minutely15.Count);
    }

    [Theory]
    [InlineData("clearsky_night", 0, false)]
    [InlineData("partlycloudy_day", 2, true)]
    [InlineData("rain", 63, true)]
    [InlineData("heavyrainandthunder_day", 95, true)]
    [InlineData("snow_night", 73, false)]
    public void MapSymbol_ConvertsMetCodes(string symbol, int code, bool isDay)
    {
        var mapped = MetNorwayMapper.MapSymbol(symbol, 20);
        Assert.Equal(code, mapped.Code);
        Assert.Equal(isDay, mapped.IsDay);
    }

    private static MetNorwayForecastResponse Sample() => new()
    {
        Properties = new MetNorwayProperties
        {
            Timeseries =
            [
                new MetNorwayTimeseries
                {
                    Time = "2026-12-23T02:00:00Z",
                    Data = new MetNorwayData
                    {
                        Instant = new MetNorwayInstant
                        {
                            Details = new MetNorwayInstantDetails
                            {
                                AirTemperature = 30.8,
                                RelativeHumidity = 55.8,
                                AirPressureAtSeaLevel = 1015.4,
                                WindSpeed = 4.3,
                                WindFromDirection = 76.5,
                                CloudAreaFraction = 25.8
                            }
                        },
                        Next1Hours = new MetNorwayPeriod
                        {
                            Summary = new MetNorwaySummary { SymbolCode = "fair_day" },
                            Details = new MetNorwayPeriodDetails { PrecipitationAmount = 0 }
                        }
                    }
                }
            ]
        }
    };
}

public class WeatherSourceSelectorTests
{
    [Fact]
    public void Auto_TriesOpenMeteoThenMetNorway()
    {
        Assert.Equal(
            [WeatherDataSource.OpenMeteo, WeatherDataSource.MetNorway],
            WeatherSourceSelector.ResolveOrder(DataSourcePreference.Auto));
    }

    [Fact]
    public void ExplicitSources_DoNotFallBack()
    {
        Assert.Equal([WeatherDataSource.OpenMeteo], WeatherSourceSelector.ResolveOrder(DataSourcePreference.OpenMeteo));
        Assert.Equal([WeatherDataSource.MetNorway], WeatherSourceSelector.ResolveOrder(DataSourcePreference.MetNorway));
        Assert.Equal("Weather data by MET Norway", WeatherSourceSelector.Attribution(WeatherDataSource.MetNorway));
    }
}

public class CardOrderManagerTests
{
    [Fact]
    public void DefaultOrder_ContainsAllCards()
    {
        var manager = new CardOrderManager();
        Assert.Equal(DashboardCards.DefaultOrder, manager.Order);
    }

    [Fact]
    public void MoveAndReset_Work()
    {
        var manager = new CardOrderManager();
        Assert.True(manager.MoveDown(DashboardCards.Hourly));
        Assert.Equal(DashboardCards.Rain, manager.Order[0]);
        Assert.Equal(DashboardCards.Hourly, manager.Order[1]);
        manager.Reset();
        Assert.Equal(DashboardCards.DefaultOrder, manager.Order);
    }

    [Fact]
    public void Normalize_DropsUnknownAndAppendsMissing()
    {
        var manager = new CardOrderManager(["radar", "unknown", "hourly"]);
        Assert.Equal("radar", manager.Order[0]);
        Assert.Equal("hourly", manager.Order[1]);
        Assert.Equal(DashboardCards.DefaultOrder.Count, manager.Order.Count);
        Assert.DoesNotContain("unknown", manager.Order);
    }
}

public class HistoricalComparisonCalculatorTests
{
    [Fact]
    public void AverageAndDelta_AreComputed()
    {
        var days = new[]
        {
            new HistoricalDayStats { Date = new DateOnly(2021, 12, 23), HighC = 30, LowC = 22, MeanC = 26, PrecipitationMm = 1 },
            new HistoricalDayStats { Date = new DateOnly(2022, 12, 23), HighC = 32, LowC = 24, MeanC = 28, PrecipitationMm = 3 }
        };
        var avg = HistoricalComparisonCalculator.Average(days, new DateOnly(2026, 12, 23));
        Assert.Equal(31, avg.HighC);
        Assert.Equal(2, HistoricalComparisonCalculator.Delta(33, 31));
        Assert.Equal("+1.0°C", HistoricalComparisonCalculator.FormatDelta(32, 31, TemperatureUnit.Celsius));
        Assert.Equal("+1.8°F", HistoricalComparisonCalculator.FormatDelta(32, 31, TemperatureUnit.Fahrenheit));
        Assert.Equal("+0.04 in", HistoricalComparisonCalculator.FormatPrecipDelta(2, 1, PrecipitationUnit.Inches));
    }
}

public class HistoricalMarineMapperTests
{
    [Fact]
    public void Marine_MapsCoastalValues()
    {
        var snapshot = HistoricalMarineMapper.ToMarine(new OpenMeteoMarineResponse
        {
            UtcOffsetSeconds = 28800,
            Current = new OpenMeteoMarineCurrentDto
            {
                Time = "2026-12-23T10:30",
                WaveHeight = 0.12,
                WavePeriod = 2.05,
                WaveDirection = 2,
                SwellWaveHeight = 0.1,
                SwellWaveDirection = 347
            },
            Daily = new OpenMeteoMarineDailyDto
            {
                Time = ["2026-12-23"],
                WaveHeightMax = [0.14],
                WaveDirectionDominant = [28],
                WavePeriodMax = [2.05]
            }
        });

        Assert.True(snapshot.IsAvailable);
        Assert.Equal(0.12, snapshot.WaveHeightM);
        Assert.Single(snapshot.Outlook);
    }

    [Fact]
    public void Marine_InlandNulls_AreUnavailable()
    {
        var snapshot = HistoricalMarineMapper.ToMarine(new OpenMeteoMarineResponse
        {
            Current = new OpenMeteoMarineCurrentDto { WaveHeight = null }
        });
        Assert.False(snapshot.IsAvailable);
    }

    [Fact]
    public void Archive_MapsDailyStats()
    {
        var stats = HistoricalMarineMapper.ToDayStats(new OpenMeteoArchiveResponse
        {
            Daily = new OpenMeteoArchiveDailyDto
            {
                Time = ["2025-12-23"],
                Temperature2mMax = [30],
                Temperature2mMin = [24.2],
                Temperature2mMean = [26.2],
                PrecipitationSum = [10]
            }
        });
        Assert.NotNull(stats);
        Assert.Equal(26.2, stats!.MeanC);
        Assert.Equal(10, stats.PrecipitationMm);
    }
}
