window.arWeather = {
  get(key) {
    try {
      return localStorage.getItem(key);
    } catch {
      return null;
    }
  },
  set(key, value) {
    try {
      localStorage.setItem(key, value);
    } catch {
      /* ignore quota / private mode */
    }
  },
  remove(key) {
    try {
      localStorage.removeItem(key);
    } catch {
      /* ignore */
    }
  },
  applyTheme(theme) {
    const root = document.documentElement;
    let resolved = theme;
    if (theme === "system") {
      resolved = window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";
    }
    root.dataset.theme = resolved;
    root.style.colorScheme = resolved;
    const meta = document.querySelector('meta[name="theme-color"]');
    if (meta) {
      meta.setAttribute("content", resolved === "light" ? "#e8eef6" : "#0b1220");
    }
  },
  watchSystemTheme(dotNetRef) {
    const media = window.matchMedia("(prefers-color-scheme: dark)");
    const handler = () => {
      if (dotNetRef) {
        dotNetRef.invokeMethodAsync("OnSystemThemeChanged");
      }
    };
    media.addEventListener("change", handler);
  },
  replaceQuery(lat, lon, name) {
    const url = new URL(window.location.href);
    url.searchParams.set("lat", lat);
    url.searchParams.set("lon", lon);
    if (name) {
      url.searchParams.set("name", name);
    } else {
      url.searchParams.delete("name");
    }
    history.replaceState(null, "", url.pathname + url.search);
  },
  readQuery() {
    const params = new URLSearchParams(window.location.search);
    return {
      lat: params.get("lat"),
      lon: params.get("lon"),
      name: params.get("name")
    };
  },
  getCurrentPosition() {
    return new Promise((resolve) => {
      if (!navigator.geolocation) {
        resolve({ ok: false, reason: "unavailable" });
        return;
      }
      navigator.geolocation.getCurrentPosition(
        (pos) => resolve({
          ok: true,
          latitude: pos.coords.latitude,
          longitude: pos.coords.longitude
        }),
        (err) => resolve({
          ok: false,
          reason: err && err.code === 1 ? "denied" : "unavailable"
        }),
        { enableHighAccuracy: false, timeout: 10000, maximumAge: 300000 }
      );
    });
  },
  watchConnectivity(dotNetRef) {
    const notify = () => {
      if (dotNetRef) {
        dotNetRef.invokeMethodAsync("OnConnectivityChanged", !navigator.onLine);
      }
    };
    window.addEventListener("online", notify);
    window.addEventListener("offline", notify);
  },
  isOffline() {
    return !navigator.onLine;
  },
  watchInstall(dotNetRef) {
    window.arWeather._installRef = dotNetRef;
    window.addEventListener("beforeinstallprompt", (event) => {
      event.preventDefault();
      window.arWeather._deferredPrompt = event;
      if (dotNetRef) {
        dotNetRef.invokeMethodAsync("OnInstallStateChanged", true, window.arWeather.isInstalled());
      }
    });
    window.addEventListener("appinstalled", () => {
      window.arWeather._deferredPrompt = null;
      if (dotNetRef) {
        dotNetRef.invokeMethodAsync("OnInstallStateChanged", false, true);
      }
    });
  },
  canInstall() {
    return !!window.arWeather._deferredPrompt;
  },
  isInstalled() {
    return window.matchMedia("(display-mode: standalone)").matches || window.navigator.standalone === true;
  },
  async installApp() {
    const promptEvent = window.arWeather._deferredPrompt;
    if (!promptEvent) return false;
    promptEvent.prompt();
    const choice = await promptEvent.userChoice;
    window.arWeather._deferredPrompt = null;
    return choice && choice.outcome === "accepted";
  }
};
