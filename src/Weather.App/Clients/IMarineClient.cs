using Weather.Core.Models;

namespace Weather.App.Clients;

public interface IMarineClient
{
    Task<MarineSnapshot> GetMarineAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
}
