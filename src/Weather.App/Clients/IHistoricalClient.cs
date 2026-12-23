using Weather.Core.Models;

namespace Weather.App.Clients;

public interface IHistoricalClient
{
    Task<HistoricalComparison> GetComparisonAsync(
        double latitude,
        double longitude,
        DateOnly today,
        HistoricalDayStats todayStats,
        string? timezone,
        CancellationToken cancellationToken = default);
}
