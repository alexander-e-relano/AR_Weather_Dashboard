using Weather.Core.Models;

namespace Weather.Core.Weather;

public static class RainSummarizer
{
    public const int BucketCount = 8;
    public const double WetThresholdMm = 0.1;
    public const double HeavyThresholdMm = 2.0;

    public static RainSummary Summarize(IReadOnlyList<MinutelyPoint> minutely, DateTimeOffset? now = null)
    {
        var buckets = TakeNextBuckets(minutely, now);
        var total = buckets.Sum(b => b.PrecipitationMm);
        var wetIndexes = buckets
            .Select((bucket, index) => (bucket, index))
            .Where(x => x.bucket.IsWet)
            .Select(x => x.index)
            .ToList();

        if (wetIndexes.Count == 0)
        {
            return new RainSummary
            {
                Headline = "No rain expected in the next 2 hours",
                Outlook = RainOutlook.Dry,
                Buckets = buckets,
                TotalMm = total
            };
        }

        var firstWet = wetIndexes[0];
        var heavy = buckets.Any(b => b.PrecipitationMm >= HeavyThresholdMm);
        var rainingNow = firstWet == 0;

        if (rainingNow && heavy)
        {
            return new RainSummary
            {
                Headline = ContinuesThrough(buckets, 0)
                    ? "Heavy rain ongoing for the next 2 hours"
                    : "Heavy rain ongoing",
                Outlook = RainOutlook.Heavy,
                Buckets = buckets,
                TotalMm = total
            };
        }

        if (rainingNow)
        {
            var lastWet = wetIndexes[^1];
            var headline = lastWet >= BucketCount - 1
                ? "Rain continuing through the next 2 hours"
                : $"Rain easing in about {(lastWet + 1) * 15} minutes";
            return new RainSummary
            {
                Headline = headline,
                Outlook = RainOutlook.Ongoing,
                Buckets = buckets,
                TotalMm = total
            };
        }

        var minutes = firstWet * 15;
        if (heavy)
        {
            return new RainSummary
            {
                Headline = minutes <= 60
                    ? $"Heavy rain starting in about {minutes} minutes"
                    : $"Heavy rain later, in about {minutes} minutes",
                Outlook = RainOutlook.Heavy,
                Buckets = buckets,
                TotalMm = total
            };
        }

        if (minutes <= 60)
        {
            return new RainSummary
            {
                Headline = $"Rain starting in about {minutes} minutes",
                Outlook = RainOutlook.StartingSoon,
                Buckets = buckets,
                TotalMm = total
            };
        }

        return new RainSummary
        {
            Headline = $"Rain later, in about {minutes} minutes",
            Outlook = RainOutlook.StartingLater,
            Buckets = buckets,
            TotalMm = total
        };
    }

    public static IReadOnlyList<RainBucket> TakeNextBuckets(IReadOnlyList<MinutelyPoint> minutely, DateTimeOffset? now = null)
    {
        IEnumerable<MinutelyPoint> source = minutely;
        if (now is { } instant)
        {
            source = minutely.Where(p => p.Time >= instant.AddMinutes(-7));
        }

        var selected = source.Take(BucketCount).ToList();
        var buckets = new List<RainBucket>(BucketCount);
        for (var i = 0; i < BucketCount; i++)
        {
            if (i < selected.Count)
            {
                var point = selected[i];
                buckets.Add(new RainBucket
                {
                    Time = point.Time,
                    PrecipitationMm = Math.Max(0, point.PrecipitationMm),
                    IsWet = point.PrecipitationMm >= WetThresholdMm
                });
            }
            else
            {
                var fallbackTime = selected.Count > 0
                    ? selected[^1].Time.AddMinutes(15 * (i - selected.Count + 1))
                    : (now ?? DateTimeOffset.UtcNow).AddMinutes(15 * i);
                buckets.Add(new RainBucket
                {
                    Time = fallbackTime,
                    PrecipitationMm = 0,
                    IsWet = false
                });
            }
        }

        return buckets;
    }

    private static bool ContinuesThrough(IReadOnlyList<RainBucket> buckets, int startIndex) =>
        buckets.Skip(startIndex).All(b => b.IsWet);
}
