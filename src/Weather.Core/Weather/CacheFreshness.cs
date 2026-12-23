namespace Weather.Core.Weather;

public static class CacheFreshness
{
    public static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(15);

    public static bool IsFresh(DateTimeOffset cachedAtUtc, DateTimeOffset nowUtc, TimeSpan? ttl = null)
    {
        var lifetime = ttl ?? DefaultTtl;
        var age = nowUtc - cachedAtUtc;
        return age >= TimeSpan.Zero && age < lifetime;
    }

    public static int AgeMinutes(DateTimeOffset cachedAtUtc, DateTimeOffset nowUtc)
    {
        var minutes = (int)Math.Floor((nowUtc - cachedAtUtc).TotalMinutes);
        return Math.Max(0, minutes);
    }

    public static string FormatOfflineBanner(DateTimeOffset cachedAtUtc, DateTimeOffset nowUtc)
    {
        var minutes = AgeMinutes(cachedAtUtc, nowUtc);
        var unit = minutes == 1 ? "min" : "min";
        return $"Updated {minutes} {unit} ago (offline cache)";
    }
}
