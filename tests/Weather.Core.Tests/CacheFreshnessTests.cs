using Weather.Core.Weather;

namespace Weather.Core.Tests;

public class CacheFreshnessTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 23, 4, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Fresh_WhenYoungerThanFifteenMinutes()
    {
        Assert.True(CacheFreshness.IsFresh(Now.AddMinutes(-14), Now));
        Assert.True(CacheFreshness.IsFresh(Now.AddMinutes(-1), Now));
    }

    [Fact]
    public void Stale_AtOrAfterFifteenMinutes()
    {
        Assert.False(CacheFreshness.IsFresh(Now.AddMinutes(-15), Now));
        Assert.False(CacheFreshness.IsFresh(Now.AddMinutes(-40), Now));
    }

    [Fact]
    public void FutureTimestamp_IsNotFresh()
    {
        Assert.False(CacheFreshness.IsFresh(Now.AddMinutes(2), Now));
    }

    [Fact]
    public void OfflineBanner_UsesWholeMinutes()
    {
        Assert.Equal("Updated 0 min ago (offline cache)", CacheFreshness.FormatOfflineBanner(Now.AddSeconds(-20), Now));
        Assert.Equal("Updated 7 min ago (offline cache)", CacheFreshness.FormatOfflineBanner(Now.AddMinutes(-7), Now));
        Assert.Equal(12, CacheFreshness.AgeMinutes(Now.AddMinutes(-12.9), Now));
    }
}
