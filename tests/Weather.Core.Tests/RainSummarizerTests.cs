using Weather.Core.Models;
using Weather.Core.Weather;

namespace Weather.Core.Tests;

public class RainSummarizerTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 23, 10, 0, 0, TimeSpan.FromHours(8));

    [Fact]
    public void Dry_AllBucketsBelowThreshold()
    {
        var summary = RainSummarizer.Summarize(Series(0, 0.02, 0, 0, 0.05, 0, 0, 0));

        Assert.Equal(RainOutlook.Dry, summary.Outlook);
        Assert.Equal("No rain expected in the next 2 hours", summary.Headline);
        Assert.Equal(8, summary.Buckets.Count);
        Assert.All(summary.Buckets, b => Assert.False(b.IsWet));
    }

    [Fact]
    public void StartingSoon_RainBeginsWithinTheHour()
    {
        var summary = RainSummarizer.Summarize(Series(0, 0, 0.4, 0.6, 0.2, 0, 0, 0));

        Assert.Equal(RainOutlook.StartingSoon, summary.Outlook);
        Assert.Equal("Rain starting in about 30 minutes", summary.Headline);
        Assert.True(summary.Buckets[2].IsWet);
    }

    [Fact]
    public void Ongoing_RainAlreadyFalling()
    {
        var summary = RainSummarizer.Summarize(Series(0.5, 0.4, 0.3, 0, 0, 0, 0, 0));

        Assert.Equal(RainOutlook.Ongoing, summary.Outlook);
        Assert.Equal("Rain easing in about 45 minutes", summary.Headline);
    }

    [Fact]
    public void Heavy_OngoingDownpour()
    {
        var summary = RainSummarizer.Summarize(Series(3.2, 2.8, 1.1, 0.4, 0, 0, 0, 0));

        Assert.Equal(RainOutlook.Heavy, summary.Outlook);
        Assert.Equal("Heavy rain ongoing", summary.Headline);
    }

    [Fact]
    public void Heavy_StartingSoon()
    {
        var summary = RainSummarizer.Summarize(Series(0, 2.5, 3.0, 1.0, 0, 0, 0, 0));

        Assert.Equal(RainOutlook.Heavy, summary.Outlook);
        Assert.Equal("Heavy rain starting in about 15 minutes", summary.Headline);
    }

    [Fact]
    public void StartingLater_AfterTheFirstHour()
    {
        var summary = RainSummarizer.Summarize(Series(0, 0, 0, 0, 0, 0.8, 0.4, 0));

        Assert.Equal(RainOutlook.StartingLater, summary.Outlook);
        Assert.Equal("Rain later, in about 75 minutes", summary.Headline);
    }

    [Fact]
    public void PadsToEightBuckets_WhenSeriesIsShort()
    {
        var summary = RainSummarizer.Summarize(Series(0, 0, 0));
        Assert.Equal(8, summary.Buckets.Count);
        Assert.Equal(RainOutlook.Dry, summary.Outlook);
    }

    [Fact]
    public void OngoingThroughWindow_ReportsContinuing()
    {
        var summary = RainSummarizer.Summarize(Series(0.4, 0.4, 0.5, 0.3, 0.3, 0.2, 0.2, 0.2));
        Assert.Equal("Rain continuing through the next 2 hours", summary.Headline);
    }

    private static List<MinutelyPoint> Series(params double[] amounts) =>
        amounts.Select((mm, i) => new MinutelyPoint
        {
            Time = Start.AddMinutes(15 * i),
            PrecipitationMm = mm,
            WeatherCode = mm >= 0.1 ? 61 : 1
        }).ToList();
}
