using System.Globalization;
using System.Net.Http.Json;
using Weather.Core.Api;
using Weather.Core.Models;
using Weather.Core.Weather;

namespace Weather.App.Clients;

public sealed class OpenMeteoHistoricalClient(HttpClient http) : IHistoricalClient
{
    public async Task<HistoricalComparison> GetComparisonAsync(
        double latitude,
        double longitude,
        DateOnly today,
        HistoricalDayStats todayStats,
        string? timezone,
        CancellationToken cancellationToken = default)
    {
        var lastYear = await FetchDayAsync(latitude, longitude, today.AddYears(-1), timezone, cancellationToken);
        var years = new List<HistoricalDayStats>();
        for (var i = 1; i <= 5; i++)
        {
            var day = await FetchDayAsync(latitude, longitude, today.AddYears(-i), timezone, cancellationToken);
            if (day is not null)
            {
                years.Add(day);
            }
        }

        return new HistoricalComparison
        {
            Today = todayStats,
            LastYear = lastYear,
            FiveYearAverage = years.Count == 0 ? null : HistoricalComparisonCalculator.Average(years, today)
        };
    }

    private async Task<HistoricalDayStats?> FetchDayAsync(
        double latitude,
        double longitude,
        DateOnly date,
        string? timezone,
        CancellationToken cancellationToken)
    {
        var lat = latitude.ToString("F4", CultureInfo.InvariantCulture);
        var lon = longitude.ToString("F4", CultureInfo.InvariantCulture);
        var day = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var zone = string.IsNullOrWhiteSpace(timezone) ? "auto" : timezone;
        var url =
            "https://archive-api.open-meteo.com/v1/archive" +
            $"?latitude={lat}&longitude={lon}&start_date={day}&end_date={day}" +
            "&daily=temperature_2m_max,temperature_2m_min,temperature_2m_mean,precipitation_sum" +
            $"&timezone={Uri.EscapeDataString(zone)}";

        var response = await http.GetFromJsonAsync<OpenMeteoArchiveResponse>(url, cancellationToken);
        return response is null ? null : HistoricalMarineMapper.ToDayStats(response);
    }
}
