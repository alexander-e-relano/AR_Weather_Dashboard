using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Weather.App;
using Weather.App.Clients;
using Weather.App.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(_ => new HttpClient { Timeout = TimeSpan.FromSeconds(20) });
builder.Services.AddScoped<IWeatherClient, OpenMeteoWeatherClient>();
builder.Services.AddScoped<IAirQualityClient, OpenMeteoAirQualityClient>();
builder.Services.AddScoped<IGeocodingClient, OpenMeteoGeocodingClient>();
builder.Services.AddScoped<BrowserStorage>();
builder.Services.AddScoped<DashboardState>();

await builder.Build().RunAsync();
