using System.Globalization;
using Weather.Core.Models;

namespace Weather.Core.Api;

public static class HistoricalMarineMapper
{
    public static HistoricalDayStats? ToDayStats(OpenMeteoArchiveResponse response)
    {
        var daily = response.Daily;
        if (daily?.Time is null || daily.Time.Count == 0)
        {
            return null;
        }

        var high = ValueAt(daily.Temperature2mMax, 0);
        var low = ValueAt(daily.Temperature2mMin, 0);
        var mean = daily.Temperature2mMean is { Count: > 0 } && daily.Temperature2mMean[0] is { } meanValue
            ? meanValue
            : (high + low) / 2.0;

        return new HistoricalDayStats
        {
            Date = DateOnly.Parse(daily.Time[0], CultureInfo.InvariantCulture),
            HighC = high,
            LowC = low,
            MeanC = mean,
            PrecipitationMm = ValueAt(daily.PrecipitationSum, 0)
        };
    }

    public static MarineSnapshot ToMarine(OpenMeteoMarineResponse response)
    {
        var current = response.Current;
        if (current?.WaveHeight is null)
        {
            return new MarineSnapshot { IsAvailable = false };
        }

        var offset = TimeSpan.FromSeconds(response.UtcOffsetSeconds);
        var outlook = new List<MarineOutlookDay>();
        if (response.Daily?.Time is { } times)
        {
            for (var i = 0; i < times.Count; i++)
            {
                if (response.Daily.WaveHeightMax is null || i >= response.Daily.WaveHeightMax.Count
                    || response.Daily.WaveHeightMax[i] is null)
                {
                    continue;
                }

                outlook.Add(new MarineOutlookDay
                {
                    Date = DateOnly.Parse(times[i], CultureInfo.InvariantCulture),
                    WaveHeightMaxM = response.Daily.WaveHeightMax[i] ?? 0,
                    WaveDirectionDeg = (int)Math.Round(ValueAt(response.Daily.WaveDirectionDominant, i)),
                    WavePeriodMaxS = ValueAt(response.Daily.WavePeriodMax, i)
                });
            }
        }

        return new MarineSnapshot
        {
            IsAvailable = true,
            Time = ParseTime(current.Time, offset),
            WaveHeightM = current.WaveHeight ?? 0,
            WavePeriodS = current.WavePeriod ?? 0,
            WaveDirectionDeg = (int)Math.Round(current.WaveDirection ?? 0),
            SwellHeightM = current.SwellWaveHeight ?? 0,
            SwellDirectionDeg = (int)Math.Round(current.SwellWaveDirection ?? 0),
            Outlook = outlook
        };
    }

    private static double ValueAt(List<double?>? values, int index) =>
        values is not null && index < values.Count ? values[index] ?? 0 : 0;

    private static DateTimeOffset ParseTime(string? value, TimeSpan offset)
    {
        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var local))
        {
            return new DateTimeOffset(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), offset);
        }

        return DateTimeOffset.UtcNow.ToOffset(offset);
    }
}
