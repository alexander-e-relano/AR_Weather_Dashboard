# AR Weather

AR Weather is a zero-cost weather dashboard built with .NET 10 Blazor WebAssembly. It runs entirely in the browser and deploys as a static site on GitHub Pages.

Live site: [https://alexander-e-relano.github.io/AR_Weather_Dashboard/](https://alexander-e-relano.github.io/AR_Weather_Dashboard/)

## Features

- Current conditions with a day/night-aware hero and weather-reactive backgrounds
- 48-hour hourly strip and inline SVG temperature / precipitation chart
- 10-day forecast with range bars
- Location search, saved places, and optional browser geolocation
- Next-2-hour rain outlook from 15-minute precipitation
- Wind, humidity, UV, pressure, visibility, sun times, and moon phase
- US AQI with PM2.5 and PM10
- RainViewer precipitation radar with play/pause and a timeline scrubber
- MET Norway backup forecast with an Auto / Open-Meteo / MET Norway source selector
- Reorderable dashboard cards persisted in localStorage
- Historical comparison against last year and a 5-year average
- Marine conditions for coastal locations, with a clean inland empty state
- Installable PWA, metric/imperial units, dark/light/system theme, and a 15-minute offline cache

## Architecture

- `src/Weather.Core` — domain models, mapping, unit conversion, radar parsing, source fallback, card order, historical deltas, and marine mapping
- `src/Weather.App` — Blazor WebAssembly UI, typed API clients, localStorage, PWA shell
- `tests/Weather.Core.Tests` — xUnit coverage for the core library

## Local development

```bash
dotnet test ARWeather.slnx
dotnet run --project src/Weather.App
```

The published app uses `<base href="/AR_Weather_Dashboard/">` for GitHub Pages. After `dotnet publish`, serve `publish/wwwroot` under that path.

## Data sources

- [Open-Meteo](https://open-meteo.com/) forecast, air quality, geocoding, archive, and marine APIs
- [MET Norway Locationforecast](https://api.met.no/) as the backup forecast source
- [RainViewer](https://www.rainviewer.com/) recent precipitation radar
- [OpenStreetMap](https://www.openstreetmap.org/) map tiles
- Location search data from [GeoNames](https://www.geonames.org/)
- Official Philippine severe-weather bulletins: [PAGASA](https://www.pagasa.dost.gov.ph/)

No API keys, backend server, or paid services are required.
