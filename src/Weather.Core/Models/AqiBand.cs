namespace Weather.Core.Models;

public enum AqiCategory
{
    Good,
    Moderate,
    UnhealthyForSensitiveGroups,
    Unhealthy,
    VeryUnhealthy,
    Hazardous
}

public sealed record AqiBand(
    AqiCategory Category,
    string Label,
    string ShortLabel,
    int MinInclusive,
    int MaxInclusive);
