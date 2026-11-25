// @ts-nocheck
// ===== SW - JACKSON BUSINESS CENTER =====
const CACHE_NAME = 'jackson-v1';

const FILES_TO_CACHE = [
  '/',
  '/manifest.json',
  '/jackson-icon-192.png',
  '/jackson-icon-512.png',
  '/vente-offline.html'
];

self.addEventListener('install', (event) => {
  event.waitUntil(
    caches.open(CACHE_NAME).then((cache) => cache.addAll(FILES_TO_CACHE)).then(() => self.skipWaiting())
  );
});

self.addEventListener('activate', (event) => {
  event.waitUntil(
    caches.keys().then((keys) => Promise.all(keys.map((k) => (k !== CACHE_NAME ? caches.delete(k) : null)))).then(() => self.clients.claim())
  );
});

self.addEventListener('fetch', (event) => {
  const url = new URL(event.request.url);
  if (url.pathname.startsWith('/_framework') || url.pathname.startsWith('/_blazor') || url.pathname.startsWith('/api')) {
    return;
  }
  event.respondWith(
    fetch(event.request).then((response) => {
      const clone = response.clone();
      if (event.request.method === 'GET' && response.ok) {
        caches.open(CACHE_NAME).then((cache) => cache.put(event.request, clone));
      }
      return response;
    }).catch(() => {
      return caches.match(event.request).then((cached) => {
        if (cached) return cached;
        if (event.request.mode === 'navigate') {
          return caches.match('/vente-offline.html');
        }
        return new Response('Offline', { status: 503 });
      });
    })
  );
});
