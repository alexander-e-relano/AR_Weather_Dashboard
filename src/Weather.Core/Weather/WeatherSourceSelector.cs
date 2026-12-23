using Weather.Core.Models;

namespace Weather.Core.Weather;

public static class WeatherSourceSelector
{
    public static IReadOnlyList<WeatherDataSource> ResolveOrder(DataSourcePreference preference) =>
        preference switch
        {
            DataSourcePreference.OpenMeteo => [WeatherDataSource.OpenMeteo],
            DataSourcePreference.MetNorway => [WeatherDataSource.MetNorway],
            _ => [WeatherDataSource.OpenMeteo, WeatherDataSource.MetNorway]
        };

    public static string DisplayName(WeatherDataSource source) =>
        source == WeatherDataSource.MetNorway ? "MET Norway" : "Open-Meteo";

    public static string Attribution(WeatherDataSource source) =>
        source == WeatherDataSource.MetNorway
            ? "Weather data by MET Norway"
            : "Weather data by Open-Meteo.com";
}
