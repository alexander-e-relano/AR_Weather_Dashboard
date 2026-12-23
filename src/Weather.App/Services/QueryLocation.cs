namespace Weather.App.Services;

public sealed class QueryLocation
{
    public string? Lat { get; set; }
    public string? Lon { get; set; }
    public string? Name { get; set; }
}

public sealed class GeoPositionResult
{
    public bool Ok { get; set; }
    public string? Reason { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
