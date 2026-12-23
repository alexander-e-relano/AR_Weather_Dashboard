using System.Globalization;
using Weather.Core.Models;

namespace Weather.Core.Api;

public static class OpenMeteoMapper
{
    public static ForecastBundle ToForecast(OpenMeteoForecastResponse response, DateTimeOffset fetchedAtUtc)
    {
        var offset = TimeSpan.FromSeconds(response.UtcOffsetSeconds);
        var current = response.Current ?? throw new InvalidOperationException("Forecast response is missing current conditions.");
        var hourly = MapHourly(response.Hourly, offset);
        var daily = MapDaily(response.Daily, offset);
        var minutely = MapMinutely(response.Minutely15, offset);

        return new ForecastBundle
        {
            Latitude = response.Latitude,
            Longitude = response.Longitude,
            Timezone = response.Timezone ?? "UTC",
            UtcOffsetSeconds = response.UtcOffsetSeconds,
            FetchedAtUtc = fetchedAtUtc,
            Current = new CurrentConditions
            {
                Time = ParseTime(current.Time, offset),
                TemperatureC = current.Temperature2m ?? 0,
                ApparentTemperatureC = current.ApparentTemperature ?? current.Temperature2m ?? 0,
                RelativeHumidity = (int)Math.Round(current.RelativeHumidity2m ?? 0),
                DewPointC = current.DewPoint2m ?? 0,
                SurfacePressureHpa = current.SurfacePressure ?? 0,
                WindSpeedKmh = current.WindSpeed10m ?? 0,
                WindGustsKmh = current.WindGusts10m ?? 0,
                WindDirectionDeg = (int)Math.Round(current.WindDirection10m ?? 0),
                UvIndex = current.UvIndex ?? 0,
                VisibilityM = current.Visibility ?? 0,
                WeatherCode = (int)Math.Round(current.WeatherCode ?? 0),
                IsDay = (current.IsDay ?? 1) >= 0.5,
                PrecipitationMm = current.Precipitation ?? 0,
                CloudCover = (int)Math.Round(current.CloudCover ?? 0)
            },
            Hourly = hourly,
            Daily = daily,
            Minutely15 = minutely
        };
    }

    public static AirQualitySnapshot ToAirQuality(OpenMeteoAirQualityResponse response, DateTimeOffset fetchedAtUtc)
    {
        var current = response.Current ?? throw new InvalidOperationException("Air quality response is missing current values.");
        var offset = TimeSpan.FromSeconds(response.UtcOffsetSeconds);
        return new AirQualitySnapshot
        {
            Time = ParseTime(current.Time, offset),
            UsAqi = (int)Math.Round(current.UsAqi ?? 0),
            Pm25 = current.Pm25 ?? 0,
            Pm10 = current.Pm10 ?? 0,
            FetchedAtUtc = fetchedAtUtc
        };
    }

    public static IReadOnlyList<GeocodingResult> ToGeocoding(OpenMeteoGeocodingResponse response)
    {
        if (response.Results is null)
        {
            return [];
        }

        return response.Results
            .Where(r => !string.IsNullOrWhiteSpace(r.Name))
            .Select(r => new GeocodingResult
            {
                Name = r.Name!,
                Admin1 = r.Admin1,
                Country = r.Country,
                CountryCode = r.CountryCode,
                Latitude = r.Latitude,
                Longitude = r.Longitude,
                Timezone = r.Timezone
            })
            .ToList();
    }

    public static IReadOnlyList<HourlyPoint> UpcomingHours(IReadOnlyList<HourlyPoint> hourly, DateTimeOffset now, int count)
    {
        var currentHour = new DateTimeOffset(now.Year, now.Month, now.Day, now.Hour, 0, 0, now.Offset);
        return hourly
            .Where(h => h.Time >= currentHour)
            .Take(count)
            .ToList();
    }

    private static List<HourlyPoint> MapHourly(OpenMeteoHourlyDto? hourly, TimeSpan offset)
    {
        if (hourly?.Time is null)
        {
            return [];
        }

        var list = new List<HourlyPoint>(hourly.Time.Count);
        for (var i = 0; i < hourly.Time.Count; i++)
        {
            list.Add(new HourlyPoint
            {
                Time = ParseTime(hourly.Time[i], offset),
                TemperatureC = ValueAt(hourly.Temperature2m, i),
                ApparentTemperatureC = ValueAt(hourly.ApparentTemperature, i),
                PrecipitationProbability = (int)Math.Round(ValueAt(hourly.PrecipitationProbability, i)),
                PrecipitationMm = ValueAt(hourly.Precipitation, i),
                WeatherCode = (int)Math.Round(ValueAt(hourly.WeatherCode, i)),
                WindSpeedKmh = ValueAt(hourly.WindSpeed10m, i),
                WindDirectionDeg = (int)Math.Round(ValueAt(hourly.WindDirection10m, i)),
                IsDay = ValueAt(hourly.IsDay, i) >= 0.5,
                UvIndex = ValueAt(hourly.UvIndex, i),
                RelativeHumidity = (int)Math.Round(ValueAt(hourly.RelativeHumidity2m, i))
            });
        }

        return list;
    }

    private static List<DailyPoint> MapDaily(OpenMeteoDailyDto? daily, TimeSpan offset)
    {
        if (daily?.Time is null)
        {
            return [];
        }

        var list = new List<DailyPoint>(daily.Time.Count);
        for (var i = 0; i < daily.Time.Count; i++)
        {
            list.Add(new DailyPoint
            {
                Date = DateOnly.Parse(daily.Time[i], CultureInfo.InvariantCulture),
                WeatherCode = (int)Math.Round(ValueAt(daily.WeatherCode, i)),
                TemperatureMaxC = ValueAt(daily.Temperature2mMax, i),
                TemperatureMinC = ValueAt(daily.Temperature2mMin, i),
                PrecipitationProbabilityMax = (int)Math.Round(ValueAt(daily.PrecipitationProbabilityMax, i)),
                PrecipitationSumMm = ValueAt(daily.PrecipitationSum, i),
                Sunrise = ParseOptionalTime(daily.Sunrise, i, offset),
                Sunset = ParseOptionalTime(daily.Sunset, i, offset),
                UvIndexMax = ValueAt(daily.UvIndexMax, i),
                WindSpeedMaxKmh = ValueAt(daily.WindSpeed10mMax, i),
                WindGustsMaxKmh = ValueAt(daily.WindGusts10mMax, i),
                WindDirectionDominantDeg = (int)Math.Round(ValueAt(daily.WindDirection10mDominant, i))
            });
        }

        return list;
    }

    private static List<MinutelyPoint> MapMinutely(OpenMeteoMinutelyDto? minutely, TimeSpan offset)
    {
        if (minutely?.Time is null)
        {
            return [];
        }

        var list = new List<MinutelyPoint>(minutely.Time.Count);
        for (var i = 0; i < minutely.Time.Count; i++)
        {
            list.Add(new MinutelyPoint
            {
                Time = ParseTime(minutely.Time[i], offset),
                PrecipitationMm = ValueAt(minutely.Precipitation, i),
                WeatherCode = (int)Math.Round(ValueAt(minutely.WeatherCode, i))
            });
        }

        return list;
    }

    private static double ValueAt(List<double?>? values, int index) =>
        values is not null && index < values.Count ? values[index] ?? 0 : 0;

    private static DateTimeOffset ParseTime(string? value, TimeSpan offset)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return DateTimeOffset.UtcNow.ToOffset(offset);
        }

        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var local))
        {
            return new DateTimeOffset(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), offset);
        }

        return DateTimeOffset.UtcNow.ToOffset(offset);
    }

    private static DateTimeOffset? ParseOptionalTime(List<string>? values, int index, TimeSpan offset)
    {
        if (values is null || index >= values.Count || string.IsNullOrWhiteSpace(values[index]))
        {
            return null;
        }

        return ParseTime(values[index], offset);
    }
}
