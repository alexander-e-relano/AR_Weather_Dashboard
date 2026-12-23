using Weather.Core.Weather;

namespace Weather.Core.Tests;

public class MoonPhaseCalculatorTests
{
    [Fact]
    public void KnownNewMoon_HasNearZeroPhaseAndIllumination()
    {
        var info = MoonPhaseCalculator.Calculate(new DateTime(2000, 1, 6, 18, 14, 0, DateTimeKind.Utc));
        Assert.InRange(info.Phase, 0, 0.01);
        Assert.InRange(info.Illumination, 0, 0.01);
        Assert.Equal("New moon", info.Name);
    }

    [Fact]
    public void HalfSynodicMonthLater_IsNearFullMoon()
    {
        var full = new DateTime(2000, 1, 6, 18, 14, 0, DateTimeKind.Utc)
            .AddDays(MoonPhaseCalculator.SynodicMonthDays / 2);
        var info = MoonPhaseCalculator.Calculate(full);
        Assert.InRange(info.Phase, 0.49, 0.51);
        Assert.InRange(info.Illumination, 0.98, 1.0);
        Assert.Equal("Full moon", info.Name);
    }

    [Fact]
    public void PhaseNames_CoverTheCycle()
    {
        Assert.Equal("New moon", MoonPhaseCalculator.NameForPhase(0.0));
        Assert.Equal("Waxing crescent", MoonPhaseCalculator.NameForPhase(0.12));
        Assert.Equal("First quarter", MoonPhaseCalculator.NameForPhase(0.25));
        Assert.Equal("Waxing gibbous", MoonPhaseCalculator.NameForPhase(0.37));
        Assert.Equal("Full moon", MoonPhaseCalculator.NameForPhase(0.50));
        Assert.Equal("Waning gibbous", MoonPhaseCalculator.NameForPhase(0.62));
        Assert.Equal("Last quarter", MoonPhaseCalculator.NameForPhase(0.75));
        Assert.Equal("Waning crescent", MoonPhaseCalculator.NameForPhase(0.87));
        Assert.Equal("New moon", MoonPhaseCalculator.NameForPhase(0.99));
    }

    [Fact]
    public void Illumination_StaysWithinUnitInterval()
    {
        var start = new DateTime(2026, 12, 23, 0, 0, 0, DateTimeKind.Utc);
        for (var i = 0; i < 30; i++)
        {
            var info = MoonPhaseCalculator.Calculate(start.AddDays(i));
            Assert.InRange(info.Illumination, 0, 1);
            Assert.InRange(info.Phase, 0, 1);
        }
    }
}
