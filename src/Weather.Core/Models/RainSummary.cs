namespace Weather.Core.Models;

public enum RainOutlook
{
    Dry,
    StartingSoon,
    StartingLater,
    Ongoing,
    Heavy
}

public sealed class RainBucket
{
    public required DateTimeOffset Time { get; init; }
    public double PrecipitationMm { get; init; }
    public bool IsWet { get; init; }
}

public sealed class RainSummary
{
    public required string Headline { get; init; }
    public required RainOutlook Outlook { get; init; }
    public required IReadOnlyList<RainBucket> Buckets { get; init; }
    public double TotalMm { get; init; }
}
