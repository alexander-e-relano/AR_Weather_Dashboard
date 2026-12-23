window.arWeatherRadar = {
  map: null,
  layer: null,
  init(elementId, lat, lon) {
    if (!window.L) return;
    this.destroy();
    const el = document.getElementById(elementId);
    if (!el) return;
    this.map = L.map(el, { zoomControl: true, attributionControl: true }).setView([lat, lon], 6);
    L.tileLayer("https://tile.openstreetmap.org/{z}/{x}/{y}.png", {
      maxZoom: 12,
      attribution: "&copy; OpenStreetMap"
    }).addTo(this.map);
    setTimeout(() => this.map && this.map.invalidateSize(), 80);
  },
  setView(lat, lon) {
    if (this.map) this.map.setView([lat, lon], this.map.getZoom() || 6);
  },
  showFrame(urlTemplate) {
    if (!this.map || !window.L) return;
    if (this.layer) {
      this.map.removeLayer(this.layer);
    }
    this.layer = L.tileLayer(urlTemplate, {
      opacity: 0.72,
      maxZoom: 12,
      attribution: "RainViewer"
    }).addTo(this.map);
  },
  destroy() {
    if (this.map) {
      this.map.remove();
      this.map = null;
      this.layer = null;
    }
  }
};
