using Weather.Core.Models;

namespace Weather.App.Clients;

public interface IRadarClient
{
    Task<IReadOnlyList<RainViewerFrame>> GetPastFramesAsync(CancellationToken cancellationToken = default);
}
