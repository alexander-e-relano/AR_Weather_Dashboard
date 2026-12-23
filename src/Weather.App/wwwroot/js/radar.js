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
    if (this.layer && this.layer._url === urlTemplate) return;
    const next = L.tileLayer(urlTemplate, {
      opacity: 0.72,
      maxZoom: 12,
      attribution: "RainViewer"
    });
    const finish = () => {
      if (this.pending !== next) return;
      if (this.layer && this.layer !== next) {
        this.map.removeLayer(this.layer);
      }
      this.layer = next;
      this.pending = null;
    };
    next.once("load", finish);
    next.addTo(this.map);
    this.pending = next;
    setTimeout(finish, 1200);
  },
  destroy() {
    if (this.map) {
      this.map.remove();
      this.map = null;
      this.layer = null;
    }
  }
};
