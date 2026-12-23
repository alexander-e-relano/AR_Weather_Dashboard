self.importScripts('./service-worker-assets.js');
self.addEventListener('install', event => event.waitUntil(onInstall(event)));
self.addEventListener('activate', event => event.waitUntil(onActivate(event)));
self.addEventListener('fetch', event => event.respondWith(onFetch(event)));

const cacheNamePrefix = 'ar-weather-shell-';
const cacheName = `${cacheNamePrefix}${self.assetsManifest.version}`;
const offlineAssetsInclude = [ /\.dll$/, /\.pdb$/, /\.wasm/, /\.html/, /\.js$/, /\.json$/, /\.css$/, /\.woff2?$/, /\.png$/, /\.jpe?g$/, /\.gif$/, /\.ico$/, /\.svg$/, /\.blat$/, /\.dat$/, /\.webmanifest$/ ];
const offlineAssetsExclude = [ /^service-worker\.js$/ ];

const base = "/AR_Weather_Dashboard/";
const baseUrl = new URL(base, self.origin);

async function onInstall(event) {
    const assetsRequests = self.assetsManifest.assets
        .filter(asset => offlineAssetsInclude.some(pattern => pattern.test(asset.url)))
        .filter(asset => !offlineAssetsExclude.some(pattern => pattern.test(asset.url)))
        .map(asset => new Request(new URL(asset.url, baseUrl), { integrity: asset.hash, cache: 'no-cache' }));
    const cache = await caches.open(cacheName);
    await cache.addAll(assetsRequests);
    await cache.add(new Request(new URL('index.html', baseUrl), { cache: 'reload' }));
    self.skipWaiting();
}

async function onActivate(event) {
    const cacheKeys = await caches.keys();
    await Promise.all(cacheKeys
        .filter(key => key.startsWith(cacheNamePrefix) && key !== cacheName)
        .map(key => caches.delete(key)));
    await self.clients.claim();
}

async function onFetch(event) {
    if (event.request.method !== 'GET') {
        return fetch(event.request);
    }

    const url = new URL(event.request.url);
    if (url.origin !== self.origin) {
        return fetch(event.request);
    }

    if (event.request.mode === 'navigate') {
        try {
            const fresh = await fetch(event.request);
            const cache = await caches.open(cacheName);
            cache.put(new URL('index.html', baseUrl), fresh.clone());
            return fresh;
        } catch {
            const cache = await caches.open(cacheName);
            return (await cache.match(new URL('index.html', baseUrl))) || Response.error();
        }
    }

    const cache = await caches.open(cacheName);
    const cached = await cache.match(event.request);
    if (cached) {
        return cached;
    }

    try {
        const fresh = await fetch(event.request);
        if (fresh.ok) {
            cache.put(event.request, fresh.clone());
        }
        return fresh;
    } catch {
        return cached || Response.error();
    }
}
