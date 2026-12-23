using Weather.Core.Models;

namespace Weather.App.Clients;

public interface IWeatherClient
{
    Task<ForecastBundle> GetForecastAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
}
