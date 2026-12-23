using Weather.Core.Models;
using Weather.Core.Weather;

namespace Weather.Core.Tests;

public class LocationListManagerTests
{
    [Fact]
    public void EmptySeed_DefaultsToManila()
    {
        var manager = new LocationListManager();
        Assert.Single(manager.Locations);
        Assert.Equal("Manila", manager.Locations[0].Name);
        Assert.Equal("Metro Manila", manager.Locations[0].Region);
        Assert.Equal(14.5995, manager.Locations[0].Latitude);
        Assert.Equal(120.9842, manager.Locations[0].Longitude);
        Assert.Equal("Asia/Manila", manager.Locations[0].Timezone);
    }

    [Fact]
    public void Add_DedupesNearbyCoordinates()
    {
        var manager = new LocationListManager();
        var tokyo = Tokyo();
        Assert.True(manager.Add(tokyo));
        Assert.False(manager.Add(tokyo with { Name = "Tokyo Metropolis" }));
        Assert.Equal(2, manager.Locations.Count);
    }

    [Fact]
    public void Remove_LastLocation_ReseedsManila()
    {
        var manager = new LocationListManager();
        Assert.True(manager.Remove(manager.Locations[0].Id));
        Assert.Single(manager.Locations);
        Assert.Equal("Manila", manager.Locations[0].Name);
    }

    [Fact]
    public void Reorder_MovesItemsUpAndDown()
    {
        var manager = new LocationListManager();
        manager.Add(Tokyo());
        manager.Add(Osaka());

        Assert.True(manager.MoveUp(Osaka().Id));
        Assert.Equal(["Manila", "Osaka", "Tokyo"], manager.Locations.Select(l => l.Name));

        Assert.True(manager.MoveDown(manager.Locations[0].Id));
        Assert.Equal(["Osaka", "Manila", "Tokyo"], manager.Locations.Select(l => l.Name));

        Assert.False(manager.MoveUp(manager.Locations[0].Id));
        Assert.False(manager.MoveDown(manager.Locations[^1].Id));
    }

    private static SavedLocation Tokyo() => new()
    {
        Id = SavedLocation.CreateId(35.6762, 139.6503),
        Name = "Tokyo",
        Region = "Tokyo",
        Country = "Japan",
        Latitude = 35.6762,
        Longitude = 139.6503,
        Timezone = "Asia/Tokyo"
    };

    private static SavedLocation Osaka() => new()
    {
        Id = SavedLocation.CreateId(34.6937, 135.5023),
        Name = "Osaka",
        Region = "Osaka",
        Country = "Japan",
        Latitude = 34.6937,
        Longitude = 135.5023,
        Timezone = "Asia/Tokyo"
    };
}
