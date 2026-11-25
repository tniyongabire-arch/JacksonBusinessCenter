// Service Worker - Vente OFFLINE - JacksonBusinessCenter
// Ibika page vente-offline.html muri Cache, kugira Refresh offline ikore
const CACHE_NAME = 'vente-offline-v2';
const URLS = ['/vente-offline.html', '/vente-offline'];

self.addEventListener('install', (event) => {
  event.waitUntil(
    caches.open(CACHE_NAME).then((cache) => cache.addAll(URLS)).then(() => self.skipWaiting())
  );
});

self.addEventListener('activate', (event) => {
  event.waitUntil(
    caches.keys().then((keys) => Promise.all(keys.filter((k) => k !== CACHE_NAME).map((k) => caches.delete(k)))).then(() => self.clients.claim())
  );
});

self.addEventListener('fetch', (event) => {
  const url = event.request.url;
  const isOfflinePage = url.includes('vente-offline');
  if (!isOfflinePage) return; // Ibindi bisaba (Blazor, API, /vente) - ntibihindurwe
  event.respondWith(
    fetch(event.request).then((res) => {
      // Online: bika version nshya muri Cache, subiza network
      const clone = res.clone();
      caches.open(CACHE_NAME).then((cache) => cache.put(event.request, clone));
      return res;
    }).catch(() => {
      // Offline: subiza version yabikwe muri Cache
      return caches.match(event.request).then((cached) => {
        if (cached) return cached;
        return caches.match('/vente-offline.html');
      });
    })
  );
});