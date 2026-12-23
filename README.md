# AR Weather

AR Weather is a zero-cost weather dashboard built with .NET 10 Blazor WebAssembly. It runs entirely in the browser, talks only to public Open-Meteo APIs, and deploys as a static site on GitHub Pages.

Live site: [https://alexander-e-relano.github.io/AR_Weather_Dashboard/](https://alexander-e-relano.github.io/AR_Weather_Dashboard/)

## Features

- Current conditions with a day/night-aware hero
- 48-hour hourly strip and inline SVG temperature / precipitation chart
- 10-day forecast with range bars
- Location search, saved places, and optional browser geolocation
- Next-2-hour rain outlook from 15-minute precipitation
- Wind, humidity, UV, pressure, visibility, sun times, and moon phase
- US AQI with PM2.5 and PM10
- Metric/imperial units, dark/light/system theme, and a 15-minute offline cache

## Architecture

- `src/Weather.Core` — domain models, WMO mapping, unit conversion, rain summary, AQI bands, moon phase, cache freshness, saved locations, and SVG chart geometry
- `src/Weather.App` — Blazor WebAssembly UI, typed Open-Meteo clients, localStorage, PWA shell
- `tests/Weather.Core.Tests` — xUnit coverage for the core library

## Local development

```bash
dotnet test ARWeather.slnx
dotnet run --project src/Weather.App
```

The published app uses `<base href="/AR_Weather_Dashboard/">` for GitHub Pages. After `dotnet publish`, serve `publish/wwwroot` under that path.

## Data sources

- [Open-Meteo](https://open-meteo.com/) forecast, air quality, and geocoding APIs
- Location search data from [GeoNames](https://www.geonames.org/)
- Official Philippine severe-weather bulletins: [PAGASA](https://www.pagasa.dost.gov.ph/)

No API keys, backend server, or paid services are required.
