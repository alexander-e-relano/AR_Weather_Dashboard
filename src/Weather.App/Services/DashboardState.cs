using System.Globalization;
using Microsoft.JSInterop;
using Weather.App.Clients;
using Weather.Core.Models;
using Weather.Core.Weather;

namespace Weather.App.Services;

public sealed class DashboardState : IAsyncDisposable
{
    public const string LocationsKey = "arweather.locations";
    public const string ActiveKey = "arweather.active";
    public const string UnitsKey = "arweather.units";
    public const string ThemeKey = "arweather.theme";

    private readonly IWeatherClient _weather;
    private readonly IAirQualityClient _airQuality;
    private readonly IGeocodingClient _geocoding;
    private readonly BrowserStorage _storage;
    private readonly IJSRuntime _js;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private DotNetObjectReference<DashboardState>? _themeRef;
    private CancellationTokenSource? _searchCts;

    public DashboardState(
        IWeatherClient weather,
        IAirQualityClient airQuality,
        IGeocodingClient geocoding,
        BrowserStorage storage,
        IJSRuntime js)
    {
        _weather = weather;
        _airQuality = airQuality;
        _geocoding = geocoding;
        _storage = storage;
        _js = js;
        Locations = new LocationListManager();
        Active = LocationListManager.DefaultManila;
        Units = UnitPreferences.Metric.Clone();
    }

    public event Action? Changed;

    public LocationListManager Locations { get; private set; }
    public SavedLocation Active { get; private set; }
    public UnitPreferences Units { get; private set; }
    public ThemePreference Theme { get; private set; } = ThemePreference.Dark;
    public ForecastBundle? Forecast { get; private set; }
    public AirQualitySnapshot? AirQuality { get; private set; }
    public bool IsLoading { get; private set; } = true;
    public bool IsRefreshing { get; private set; }
    public string? Error { get; private set; }
    public string? OfflineBanner { get; private set; }
    public string SearchQuery { get; set; } = string.Empty;
    public IReadOnlyList<GeocodingResult> SearchResults { get; private set; } = [];
    public bool IsSearching { get; private set; }
    public string? SearchMessage { get; private set; }
    public bool LocationsOpen { get; set; }
    public bool SettingsOpen { get; set; }
    public string? LocationNotice { get; private set; }

    public DateTimeOffset LocationNow =>
        Forecast is null
            ? DateTimeOffset.UtcNow
            : DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromSeconds(Forecast.UtcOffsetSeconds));

    public async Task InitializeAsync()
    {
        var storedLocations = await _storage.GetAsync<List<SavedLocation>>(LocationsKey);
        Locations = new LocationListManager(storedLocations);
        Units = await _storage.GetAsync<UnitPreferences>(UnitsKey) ?? UnitPreferences.Metric.Clone();
        Theme = await _storage.GetAsync<ThemePreference?>(ThemeKey) ?? ThemePreference.Dark;
        await ApplyThemeAsync();

        _themeRef = DotNetObjectReference.Create(this);
        await _js.InvokeVoidAsync("arWeather.watchSystemTheme", _themeRef);

        var query = await _js.InvokeAsync<QueryLocation>("arWeather.readQuery");
        SavedLocation? fromQuery = null;
        if (TryParseCoord(query.Lat, out var lat) && TryParseCoord(query.Lon, out var lon))
        {
            fromQuery = Locations.FindNearby(lat, lon) ?? new SavedLocation
            {
                Id = SavedLocation.CreateId(lat, lon),
                Name = string.IsNullOrWhiteSpace(query.Name) ? "Selected location" : query.Name!,
                Latitude = lat,
                Longitude = lon
            };
            Locations.Add(fromQuery);
        }

        var activeId = await _storage.GetAsync<string>(ActiveKey);
        Active = fromQuery
            ?? Locations.FindById(activeId ?? string.Empty)
            ?? Locations.Locations[0];

        await PersistLocationsAsync();
        await LoadActiveAsync(forceRefresh: false);
    }

    public async Task RefreshAsync()
    {
        await LoadActiveAsync(forceRefresh: true);
    }

    public async Task SelectLocationAsync(SavedLocation location)
    {
        Locations.Add(location);
        Active = Locations.FindById(location.Id) ?? Locations.FindNearby(location.Latitude, location.Longitude) ?? location;
        LocationsOpen = false;
        SearchQuery = string.Empty;
        SearchResults = [];
        await PersistLocationsAsync();
        await LoadActiveAsync(forceRefresh: false);
    }

    public async Task AddSearchResultAsync(GeocodingResult result)
    {
        await SelectLocationAsync(result.ToSavedLocation());
    }

    public async Task RemoveLocationAsync(string id)
    {
        Locations.Remove(id);
        if (Locations.FindById(Active.Id) is null)
        {
            Active = Locations.Locations[0];
            await LoadActiveAsync(forceRefresh: false);
        }

        await PersistLocationsAsync();
        Notify();
    }

    public async Task MoveLocationAsync(string id, int direction)
    {
        if (direction < 0)
        {
            Locations.MoveUp(id);
        }
        else
        {
            Locations.MoveDown(id);
        }

        await PersistLocationsAsync();
        Notify();
    }

    public async Task UseMyLocationAsync()
    {
        LocationNotice = null;
        var result = await _js.InvokeAsync<GeoPositionResult>("arWeather.getCurrentPosition");
        if (result.Ok)
        {
            var location = new SavedLocation
            {
                Id = SavedLocation.CreateId(result.Latitude, result.Longitude),
                Name = "My location",
                Region = null,
                Country = null,
                Latitude = result.Latitude,
                Longitude = result.Longitude
            };
            await SelectLocationAsync(location);
            return;
        }

        LocationNotice = result.Reason == "denied"
            ? "Location permission was denied. Showing Manila instead."
            : "Location is unavailable. Showing Manila instead.";
        await SelectLocationAsync(LocationListManager.DefaultManila);
    }

    public async Task SearchAsync(string query)
    {
        SearchQuery = query;
        _searchCts?.Cancel();
        _searchCts = new CancellationTokenSource();
        var token = _searchCts.Token;

        if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
        {
            SearchResults = [];
            SearchMessage = null;
            IsSearching = false;
            Notify();
            return;
        }

        IsSearching = true;
        SearchMessage = null;
        Notify();

        try
        {
            await Task.Delay(220, token);
            var results = await _geocoding.SearchAsync(query, token);
            if (token.IsCancellationRequested)
            {
                return;
            }

            SearchResults = results;
            SearchMessage = results.Count == 0 ? "No matching places found." : null;
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception)
        {
            SearchResults = [];
            SearchMessage = "Search is unavailable right now.";
        }
        finally
        {
            if (!token.IsCancellationRequested)
            {
                IsSearching = false;
                Notify();
            }
        }
    }

    public async Task SetUnitsAsync(UnitPreferences units)
    {
        Units = units.Clone();
        await _storage.SetAsync(UnitsKey, Units);
        Notify();
    }

    public async Task SetThemeAsync(ThemePreference theme)
    {
        Theme = theme;
        await _storage.SetAsync(ThemeKey, Theme);
        await ApplyThemeAsync();
        Notify();
    }

    [JSInvokable]
    public async Task OnSystemThemeChanged()
    {
        if (Theme == ThemePreference.System)
        {
            await ApplyThemeAsync();
            Notify();
        }
    }

    public async ValueTask DisposeAsync()
    {
        _searchCts?.Cancel();
        _themeRef?.Dispose();
        _gate.Dispose();
        await Task.CompletedTask;
    }

    private async Task LoadActiveAsync(bool forceRefresh)
    {
        await _gate.WaitAsync();
        try
        {
            IsRefreshing = forceRefresh || Forecast is not null;
            IsLoading = Forecast is null;
            Error = null;
            Notify();

            await SyncUrlAsync();
            await _storage.SetAsync(ActiveKey, Active.Id);

            var cacheKey = CacheKey(Active);
            var cached = await _storage.GetAsync<CachedForecastPayload>(cacheKey);
            var now = DateTimeOffset.UtcNow;

            if (!forceRefresh && cached is not null && CacheFreshness.IsFresh(cached.CachedAtUtc, now))
            {
                ApplyPayload(cached, offline: false);
                return;
            }

            try
            {
                var forecastTask = _weather.GetForecastAsync(Active.Latitude, Active.Longitude);
                var airTask = _airQuality.GetAirQualityAsync(Active.Latitude, Active.Longitude);
                await Task.WhenAll(forecastTask, airTask);

                var payload = new CachedForecastPayload
                {
                    Forecast = forecastTask.Result,
                    AirQuality = airTask.Result,
                    CachedAtUtc = DateTimeOffset.UtcNow
                };
                await _storage.SetAsync(cacheKey, payload);
                ApplyPayload(payload, offline: false);
            }
            catch (Exception)
            {
                if (cached is not null)
                {
                    ApplyPayload(cached, offline: true);
                    OfflineBanner = CacheFreshness.FormatOfflineBanner(cached.CachedAtUtc, DateTimeOffset.UtcNow);
                }
                else
                {
                    Forecast = null;
                    AirQuality = null;
                    Error = "Weather data could not be loaded. Check your connection and try Refresh.";
                    OfflineBanner = null;
                }
            }
        }
        finally
        {
            IsLoading = false;
            IsRefreshing = false;
            _gate.Release();
            Notify();
        }
    }

    private void ApplyPayload(CachedForecastPayload payload, bool offline)
    {
        Forecast = payload.Forecast;
        AirQuality = payload.AirQuality;
        OfflineBanner = offline ? CacheFreshness.FormatOfflineBanner(payload.CachedAtUtc, DateTimeOffset.UtcNow) : null;
        Error = null;
    }

    private async Task PersistLocationsAsync()
    {
        await _storage.SetAsync(LocationsKey, Locations.Locations.ToList());
        await _storage.SetAsync(ActiveKey, Active.Id);
    }

    private async Task SyncUrlAsync()
    {
        await _js.InvokeVoidAsync(
            "arWeather.replaceQuery",
            Active.Latitude.ToString("F4", CultureInfo.InvariantCulture),
            Active.Longitude.ToString("F4", CultureInfo.InvariantCulture),
            Active.Name);
    }

    private async Task ApplyThemeAsync()
    {
        var value = Theme switch
        {
            ThemePreference.Light => "light",
            ThemePreference.System => "system",
            _ => "dark"
        };
        await _js.InvokeVoidAsync("arWeather.applyTheme", value);
    }

    private static string CacheKey(SavedLocation location) =>
        $"arweather.cache.{location.Latitude:F3}.{location.Longitude:F3}";

    private static bool TryParseCoord(string? value, out double number) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number);

    private void Notify() => Changed?.Invoke();
}
