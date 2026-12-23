using System.Text.Json;
using Microsoft.JSInterop;

namespace Weather.App.Services;

public sealed class BrowserStorage(IJSRuntime js)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public async Task<T?> GetAsync<T>(string key)
    {
        var raw = await js.InvokeAsync<string?>("arWeather.get", key);
        if (string.IsNullOrWhiteSpace(raw))
        {
            return default;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(raw, JsonOptions);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value)
    {
        var raw = JsonSerializer.Serialize(value, JsonOptions);
        await js.InvokeVoidAsync("arWeather.set", key, raw);
    }

    public Task RemoveAsync(string key) => js.InvokeVoidAsync("arWeather.remove", key).AsTask();
}
