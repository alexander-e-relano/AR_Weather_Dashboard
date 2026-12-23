using Weather.Core.Models;

namespace Weather.App.Clients;

public interface IAirQualityClient
{
    Task<AirQualitySnapshot> GetAirQualityAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
}
