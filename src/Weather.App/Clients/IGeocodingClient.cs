using Weather.Core.Models;

namespace Weather.App.Clients;

public interface IGeocodingClient
{
    Task<IReadOnlyList<GeocodingResult>> SearchAsync(string query, CancellationToken cancellationToken = default);
}
