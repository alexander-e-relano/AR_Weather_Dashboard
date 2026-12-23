using Weather.Core.Models;

namespace Weather.Core.Weather;

public sealed class LocationListManager
{
    public static SavedLocation DefaultManila { get; } = new()
    {
        Id = SavedLocation.CreateId(14.5995, 120.9842),
        Name = "Manila",
        Region = "Metro Manila",
        Country = "Philippines",
        Latitude = 14.5995,
        Longitude = 120.9842,
        Timezone = "Asia/Manila"
    };

    private readonly List<SavedLocation> _locations;

    public LocationListManager(IEnumerable<SavedLocation>? seed = null)
    {
        _locations = [];
        if (seed is not null)
        {
            foreach (var location in seed)
            {
                Add(location);
            }
        }

        if (_locations.Count == 0)
        {
            _locations.Add(DefaultManila);
        }
    }

    public IReadOnlyList<SavedLocation> Locations => _locations;

    public bool Add(SavedLocation location)
    {
        if (_locations.Any(existing => IsDuplicate(existing, location)))
        {
            return false;
        }

        _locations.Add(Normalize(location));
        return true;
    }

    public bool Remove(string id)
    {
        var index = _locations.FindIndex(l => l.Id == id);
        if (index < 0)
        {
            return false;
        }

        _locations.RemoveAt(index);
        if (_locations.Count == 0)
        {
            _locations.Add(DefaultManila);
        }

        return true;
    }

    public bool MoveUp(string id) => Move(id, -1);

    public bool MoveDown(string id) => Move(id, 1);

    public SavedLocation? FindById(string id) =>
        _locations.FirstOrDefault(l => l.Id == id);

    public SavedLocation? FindNearby(double latitude, double longitude, double tolerance = 0.05) =>
        _locations.FirstOrDefault(l =>
            Math.Abs(l.Latitude - latitude) <= tolerance &&
            Math.Abs(l.Longitude - longitude) <= tolerance);

    public static bool IsDuplicate(SavedLocation a, SavedLocation b) =>
        string.Equals(a.Id, b.Id, StringComparison.Ordinal) ||
        (Math.Abs(a.Latitude - b.Latitude) < 0.02 && Math.Abs(a.Longitude - b.Longitude) < 0.02);

    private bool Move(string id, int delta)
    {
        var index = _locations.FindIndex(l => l.Id == id);
        var target = index + delta;
        if (index < 0 || target < 0 || target >= _locations.Count)
        {
            return false;
        }

        (_locations[index], _locations[target]) = (_locations[target], _locations[index]);
        return true;
    }

    private static SavedLocation Normalize(SavedLocation location)
    {
        var id = string.IsNullOrWhiteSpace(location.Id)
            ? SavedLocation.CreateId(location.Latitude, location.Longitude)
            : location.Id;
        return location with { Id = id };
    }
}
