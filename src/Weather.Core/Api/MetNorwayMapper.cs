using System.Globalization;
using Weather.Core.Models;
using Weather.Core.Weather;

namespace Weather.Core.Api;

public static class MetNorwayMapper
{
    public static ForecastBundle ToForecast(
        MetNorwayForecastResponse response,
        double latitude,
        double longitude,
        string? timezone,
        DateTimeOffset fetchedAtUtc)
    {
        var series = response.Properties?.Timeseries
            ?? throw new InvalidOperationException("MET Norway response is missing timeseries.");
        if (series.Count == 0)
        {
            throw new InvalidOperationException("MET Norway response has an empty timeseries.");
        }

        var offset = ResolveOffset(timezone, longitude, fetchedAtUtc);
        var currentPoint = series[0];
        var currentDetails = currentPoint.Data?.Instant?.Details ?? new MetNorwayInstantDetails();
        var symbol = SymbolOf(currentPoint);
        var (code, isDay) = MapSymbol(symbol, currentDetails.CloudAreaFraction);
        var temp = currentDetails.AirTemperature ?? 0;
        var humidity = currentDetails.RelativeHumidity ?? 0;
        var windKmh = (currentDetails.WindSpeed ?? 0) * 3.6;
        var precip = currentPoint.Data?.Next1Hours?.Details?.PrecipitationAmount
            ?? currentPoint.Data?.Next6Hours?.Details?.PrecipitationAmount
            ?? 0;

        var hourly = series.Take(49).Select(point =>
        {
            var details = point.Data?.Instant?.Details ?? new MetNorwayInstantDetails();
            var pointSymbol = SymbolOf(point);
            var mapped = MapSymbol(pointSymbol, details.CloudAreaFraction);
            var amount = point.Data?.Next1Hours?.Details?.PrecipitationAmount ?? 0;
            return new HourlyPoint
            {
                Time = ParseTime(point.Time, offset),
                TemperatureC = details.AirTemperature ?? 0,
                ApparentTemperatureC = details.AirTemperature ?? 0,
                PrecipitationProbability = amount >= 0.1 ? 70 : 10,
                PrecipitationMm = amount,
                WeatherCode = mapped.Code,
                WindSpeedKmh = (details.WindSpeed ?? 0) * 3.6,
                WindDirectionDeg = (int)Math.Round(details.WindFromDirection ?? 0),
                IsDay = mapped.IsDay,
                UvIndex = 0,
                RelativeHumidity = (int)Math.Round(details.RelativeHumidity ?? 0)
            };
        }).ToList();

        var daily = hourly
            .GroupBy(h => DateOnly.FromDateTime(h.Time.DateTime))
            .Take(10)
            .Select(group => new DailyPoint
            {
                Date = group.Key,
                WeatherCode = group.Max(h => h.WeatherCode),
                TemperatureMaxC = group.Max(h => h.TemperatureC),
                TemperatureMinC = group.Min(h => h.TemperatureC),
                PrecipitationProbabilityMax = group.Max(h => h.PrecipitationProbability),
                PrecipitationSumMm = group.Sum(h => h.PrecipitationMm),
                WindSpeedMaxKmh = group.Max(h => h.WindSpeedKmh),
                WindGustsMaxKmh = group.Max(h => h.WindSpeedKmh) * 1.3,
                WindDirectionDominantDeg = group.First().WindDirectionDeg
            })
            .ToList();

        var start = ParseTime(currentPoint.Time, offset);
        var minutely = Enumerable.Range(0, 8).Select(i => new MinutelyPoint
        {
            Time = start.AddMinutes(15 * i),
            PrecipitationMm = precip / 4.0,
            WeatherCode = code
        }).ToList();

        return new ForecastBundle
        {
            Latitude = latitude,
            Longitude = longitude,
            Timezone = string.IsNullOrWhiteSpace(timezone) ? "UTC" : timezone,
            UtcOffsetSeconds = (int)offset.TotalSeconds,
            FetchedAtUtc = fetchedAtUtc,
            Current = new CurrentConditions
            {
                Time = start,
                TemperatureC = temp,
                ApparentTemperatureC = temp,
                RelativeHumidity = (int)Math.Round(humidity),
                DewPointC = DewPointC(temp, humidity),
                SurfacePressureHpa = currentDetails.AirPressureAtSeaLevel ?? 0,
                WindSpeedKmh = windKmh,
                WindGustsKmh = windKmh * 1.3,
                WindDirectionDeg = (int)Math.Round(currentDetails.WindFromDirection ?? 0),
                UvIndex = 0,
                VisibilityM = 10000,
                WeatherCode = code,
                IsDay = isDay,
                PrecipitationMm = precip,
                CloudCover = (int)Math.Round(currentDetails.CloudAreaFraction ?? 0)
            },
            Hourly = hourly,
            Daily = daily,
            Minutely15 = minutely
        };
    }

    public static (int Code, bool IsDay) MapSymbol(string? symbol, double? cloudCover)
    {
        var raw = symbol ?? string.Empty;
        var isDay = !raw.Contains("night", StringComparison.OrdinalIgnoreCase);
        var key = raw.Split('_')[0].ToLowerInvariant();
        var code = key switch
        {
            "clearsky" => 0,
            "fair" => 1,
            "partlycloudy" => 2,
            "cloudy" => 3,
            "fog" => 45,
            "lightrain" or "lightrainshowers" => 61,
            "rain" or "rainshowers" => 63,
            "heavyrain" or "heavyrainshowers" => 65,
            "lightsleet" or "sleet" or "heavysleet" => 66,
            "lightsnow" or "lightsnowshowers" => 71,
            "snow" or "snowshowers" => 73,
            "heavysnow" or "heavysnowshowers" => 75,
            "rainandthunder" or "heavyrainandthunder" or "lightrainandthunder"
                or "rainshowersandthunder" or "heavyrainshowersandthunder"
                or "sleetandthunder" or "snowandthunder" => 95,
            _ => cloudCover switch
            {
                >= 85 => 3,
                >= 40 => 2,
                >= 15 => 1,
                _ => 0
            }
        };
        return (code, isDay);
    }

    public static double DewPointC(double temperatureC, double humidity)
    {
        var rh = Math.Clamp(humidity, 1, 100);
        const double a = 17.27;
        const double b = 237.7;
        var alpha = ((a * temperatureC) / (b + temperatureC)) + Math.Log(rh / 100.0);
        return (b * alpha) / (a - alpha);
    }

    private static string? SymbolOf(MetNorwayTimeseries point) =>
        point.Data?.Next1Hours?.Summary?.SymbolCode
        ?? point.Data?.Next6Hours?.Summary?.SymbolCode
        ?? point.Data?.Next12Hours?.Summary?.SymbolCode;

    private static DateTimeOffset ParseTime(string? value, TimeSpan offset)
    {
        if (DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed))
        {
            return parsed.ToOffset(offset);
        }

        return DateTimeOffset.UtcNow.ToOffset(offset);
    }

    private static TimeSpan ResolveOffset(string? timezone, double longitude, DateTimeOffset utcNow)
    {
        if (!string.IsNullOrWhiteSpace(timezone))
        {
            try
            {
                var zone = TimeZoneInfo.FindSystemTimeZoneById(timezone);
                return zone.GetUtcOffset(utcNow);
            }
            catch (TimeZoneNotFoundException)
            {
                // Fall through to longitude estimate when the zone id is unavailable.
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        var hours = (int)Math.Round(longitude / 15.0);
        return TimeSpan.FromHours(Math.Clamp(hours, -12, 14));
    }
}
