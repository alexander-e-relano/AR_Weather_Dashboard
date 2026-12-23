using System.Globalization;
using Microsoft.JSInterop;
using Weather.App.Clients;
using Weather.Core.Api;
using Weather.Core.Models;
using Weather.Core.Weather;

namespace Weather.App.Services;

public sealed class DashboardState : IAsyncDisposable
{
    public const string LocationsKey = "arweather.locations";
    public const string ActiveKey = "arweather.active";
    public const string UnitsKey = "arweather.units";
    public const string ThemeKey = "arweather.theme";
    public const string SourceKey = "arweather.source";
    public const string MotionKey = "arweather.motion";
    public const string CardsKey = "arweather.cards";

    private readonly OpenMeteoWeatherClient _openMeteo;
    private readonly MetNorwayWeatherClient _metNorway;
    private readonly IAirQualityClient _airQuality;
    private readonly IGeocodingClient _geocoding;
    private readonly IMarineClient _marine;
    private readonly IHistoricalClient _historical;
    private readonly IRadarClient _radar;
    private readonly BrowserStorage _storage;
    private readonly IJSRuntime _js;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private DotNetObjectReference<DashboardState>? _jsRef;
    private CancellationTokenSource? _searchCts;

    public DashboardState(
        OpenMeteoWeatherClient openMeteo,
        MetNorwayWeatherClient metNorway,
        IAirQualityClient airQuality,
        IGeocodingClient geocoding,
        IMarineClient marine,
        IHistoricalClient historical,
        IRadarClient radar,
        BrowserStorage storage,
        IJSRuntime js)
    {
        _openMeteo = openMeteo;
        _metNorway = metNorway;
        _airQuality = airQuality;
        _geocoding = geocoding;
        _marine = marine;
        _historical = historical;
        _radar = radar;
        _storage = storage;
        _js = js;
        Locations = new LocationListManager();
        Active = LocationListManager.DefaultManila;
        Units = UnitPreferences.Metric.Clone();
        Cards = new CardOrderManager();
    }

    public event Action? Changed;

    public LocationListManager Locations { get; private set; }
    public SavedLocation Active { get; private set; }
    public UnitPreferences Units { get; private set; }
    public ThemePreference Theme { get; private set; } = ThemePreference.Dark;
    public DataSourcePreference SourcePreference { get; private set; } = DataSourcePreference.Auto;
    public WeatherDataSource ActiveSource { get; private set; } = WeatherDataSource.OpenMeteo;
    public bool AnimatedBackgrounds { get; private set; } = true;
    public CardOrderManager Cards { get; private set; }
    public ForecastBundle? Forecast { get; private set; }
    public AirQualitySnapshot? AirQuality { get; private set; }
    public MarineSnapshot? Marine { get; private set; }
    public HistoricalComparison? Historical { get; private set; }
    public IReadOnlyList<RainViewerFrame> RadarFrames { get; private set; } = [];
    public bool IsLoading { get; private set; } = true;
    public bool IsRefreshing { get; private set; }
    public string? Error { get; private set; }
    public string? OfflineBanner { get; private set; }
    public bool IsOffline { get; private set; }
    public string SearchQuery { get; set; } = string.Empty;
    public IReadOnlyList<GeocodingResult> SearchResults { get; private set; } = [];
    public bool IsSearching { get; private set; }
    public string? SearchMessage { get; private set; }
    public bool LocationsOpen { get; set; }
    public bool SettingsOpen { get; set; }
    public string? LocationNotice { get; private set; }
    public bool CanInstall { get; private set; }
    public bool IsInstalled { get; private set; }
    public bool ExtrasReady { get; private set; }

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
        SourcePreference = await _storage.GetAsync<DataSourcePreference?>(SourceKey) ?? DataSourcePreference.Auto;
        AnimatedBackgrounds = await _storage.GetAsync<bool?>(MotionKey) ?? true;
        Cards = new CardOrderManager(await _storage.GetAsync<List<string>>(CardsKey));
        await ApplyThemeAsync();

        _jsRef = DotNetObjectReference.Create(this);
        await _js.InvokeVoidAsync("arWeather.watchSystemTheme", _jsRef);
        await _js.InvokeVoidAsync("arWeather.watchConnectivity", _jsRef);
        await _js.InvokeVoidAsync("arWeather.watchInstall", _jsRef);
        IsOffline = await _js.InvokeAsync<bool>("arWeather.isOffline");
        CanInstall = await _js.InvokeAsync<bool>("arWeather.canInstall");
        IsInstalled = await _js.InvokeAsync<bool>("arWeather.isInstalled");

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

    public Task RefreshAsync() => LoadActiveAsync(forceRefresh: true);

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

    public Task AddSearchResultAsync(GeocodingResult result) => SelectLocationAsync(result.ToSavedLocation());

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
        if (direction < 0) Locations.MoveUp(id);
        else Locations.MoveDown(id);
        await PersistLocationsAsync();
        Notify();
    }

    public async Task UseMyLocationAsync()
    {
        LocationNotice = null;
        var result = await _js.InvokeAsync<GeoPositionResult>("arWeather.getCurrentPosition");
        if (result.Ok)
        {
            await SelectLocationAsync(new SavedLocation
            {
                Id = SavedLocation.CreateId(result.Latitude, result.Longitude),
                Name = "My location",
                Latitude = result.Latitude,
                Longitude = result.Longitude
            });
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
            if (token.IsCancellationRequested) return;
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

    public async Task SetSourcePreferenceAsync(DataSourcePreference preference)
    {
        SourcePreference = preference;
        await _storage.SetAsync(SourceKey, preference);
        await LoadActiveAsync(forceRefresh: true);
    }

    public async Task SetAnimatedBackgroundsAsync(bool enabled)
    {
        AnimatedBackgrounds = enabled;
        await _storage.SetAsync(MotionKey, enabled);
        Notify();
    }

    public async Task MoveCardAsync(string id, int direction)
    {
        if (direction < 0) Cards.MoveUp(id);
        else Cards.MoveDown(id);
        await _storage.SetAsync(CardsKey, Cards.Order.ToList());
        Notify();
    }

    public async Task ResetCardOrderAsync()
    {
        Cards.Reset();
        await _storage.SetAsync(CardsKey, Cards.Order.ToList());
        Notify();
    }

    public async Task InstallAsync()
    {
        await _js.InvokeVoidAsync("arWeather.installApp");
        CanInstall = await _js.InvokeAsync<bool>("arWeather.canInstall");
        IsInstalled = await _js.InvokeAsync<bool>("arWeather.isInstalled");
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

    [JSInvokable]
    public Task OnConnectivityChanged(bool offline)
    {
        IsOffline = offline;
        if (offline && Forecast is not null && OfflineBanner is null)
        {
            OfflineBanner = "You are offline. Showing the last saved forecast when available.";
        }

        Notify();
        return Task.CompletedTask;
    }

    [JSInvokable]
    public Task OnInstallStateChanged(bool canInstall, bool installed)
    {
        CanInstall = canInstall;
        IsInstalled = installed;
        Notify();
        return Task.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        _searchCts?.Cancel();
        _jsRef?.Dispose();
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
            Marine = null;
            Historical = null;
            ExtrasReady = false;
            Notify();

            await SyncUrlAsync();
            await _storage.SetAsync(ActiveKey, Active.Id);

            var cacheKey = CacheKey(Active);
            var cached = await _storage.GetAsync<CachedForecastPayload>(cacheKey);
            var now = DateTimeOffset.UtcNow;

            if (!forceRefresh && cached is not null && CacheFreshness.IsFresh(cached.CachedAtUtc, now)
                && SourceMatchesCache(cached))
            {
                ApplyPayload(cached, offline: false);
                await LoadExtrasAsync();
                return;
            }

            try
            {
                var (forecast, source) = await FetchForecastAsync();
                AirQualitySnapshot? air = null;
                try
                {
                    air = await _airQuality.GetAirQualityAsync(Active.Latitude, Active.Longitude);
                }
                catch (Exception)
                {
                    air = cached?.AirQuality;
                }

                var payload = new CachedForecastPayload
                {
                    Forecast = forecast,
                    AirQuality = air,
                    CachedAtUtc = DateTimeOffset.UtcNow,
                    Source = source
                };
                await _storage.SetAsync(cacheKey, payload);
                ApplyPayload(payload, offline: false);
                await LoadExtrasAsync();
            }
            catch (Exception)
            {
                if (cached is not null)
                {
                    ApplyPayload(cached, offline: true);
                    OfflineBanner = CacheFreshness.FormatOfflineBanner(cached.CachedAtUtc, DateTimeOffset.UtcNow);
                    await LoadExtrasAsync();
                }
                else
                {
                    Forecast = null;
                    AirQuality = null;
                    Error = "Weather data could not be loaded. Check your connection and try Refresh.";
                    OfflineBanner = IsOffline ? "You are offline." : null;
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

    private async Task<(ForecastBundle Forecast, WeatherDataSource Source)> FetchForecastAsync()
    {
        Exception? last = null;
        foreach (var source in WeatherSourceSelector.ResolveOrder(SourcePreference))
        {
            try
            {
                var forecast = source == WeatherDataSource.MetNorway
                    ? await _metNorway.GetForecastAsync(Active.Latitude, Active.Longitude, Active.Timezone)
                    : await _openMeteo.GetForecastAsync(Active.Latitude, Active.Longitude);
                return (forecast, source);
            }
            catch (Exception ex)
            {
                last = ex;
            }
        }

        throw last ?? new InvalidOperationException("No weather source succeeded.");
    }

    private async Task LoadExtrasAsync()
    {
        var lat = Active.Latitude;
        var lon = Active.Longitude;
        var today = Forecast?.Daily.FirstOrDefault();
        var todayStats = today is null
            ? null
            : new HistoricalDayStats
            {
                Date = today.Date,
                HighC = today.TemperatureMaxC,
                LowC = today.TemperatureMinC,
                MeanC = (today.TemperatureMaxC + today.TemperatureMinC) / 2.0,
                PrecipitationMm = today.PrecipitationSumMm
            };

        var marineTask = Safe(() => _marine.GetMarineAsync(lat, lon));
        var radarTask = Safe(() => _radar.GetPastFramesAsync());
        var historyTask = todayStats is null
            ? Task.FromResult<HistoricalComparison?>(null)
            : Safe(() => _historical.GetComparisonAsync(lat, lon, todayStats.Date, todayStats, Forecast?.Timezone));

        await Task.WhenAll(marineTask, radarTask, historyTask);
        Marine = marineTask.Result ?? new MarineSnapshot { IsAvailable = false };
        RadarFrames = radarTask.Result ?? [];
        Historical = historyTask.Result;
        ExtrasReady = true;
    }

    private static async Task<T?> Safe<T>(Func<Task<T>> action)
    {
        try
        {
            return await action();
        }
        catch (Exception)
        {
            return default;
        }
    }

    private void ApplyPayload(CachedForecastPayload payload, bool offline)
    {
        Forecast = payload.Forecast;
        AirQuality = payload.AirQuality;
        ActiveSource = payload.Source;
        OfflineBanner = offline ? CacheFreshness.FormatOfflineBanner(payload.CachedAtUtc, DateTimeOffset.UtcNow) : (IsOffline ? "You are offline. Showing the last saved forecast when available." : null);
        Error = null;
    }

    private bool SourceMatchesCache(CachedForecastPayload cached) =>
        SourcePreference == DataSourcePreference.Auto ||
        (SourcePreference == DataSourcePreference.OpenMeteo && cached.Source == WeatherDataSource.OpenMeteo) ||
        (SourcePreference == DataSourcePreference.MetNorway && cached.Source == WeatherDataSource.MetNorway);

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

    private string CacheKey(SavedLocation location) =>
        $"arweather.cache.{location.Latitude:F3}.{location.Longitude:F3}.{SourcePreference}";

    private static bool TryParseCoord(string? value, out double number) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number);

    private void Notify() => Changed?.Invoke();
}
