window.JacksonVente = {
    getQueue: function () {
        try {
            var s = localStorage.getItem('queue_ventes_v2');
            if (!s) return "[]";
            return s;
        } catch { return "[]"; }
    },
    saveQueue: function (json) {
        localStorage.setItem('queue_ventes_v2', json);
        return true;
    },
    clearQueue: function () {
        localStorage.setItem('queue_ventes_v2', '[]');
        localStorage.removeItem('queue_ventes_v2');
        localStorage.removeItem('queue_ventes');
        localStorage.setItem('queue_ventes_v2', '[]');
        localStorage.removeItem('queue_ventes_v2');
        return true;
    },
    getMode: function () { return localStorage.getItem('APP_MODE_VENTE') || 'ONLINE'; },
    setMode: function (m) { localStorage.setItem('APP_MODE_VENTE', m); },
    saveCache: function (clientsJson, agencesJson, stocksJson) {
        localStorage.setItem('CACHE_CLIENTS_VENTE', clientsJson);
        localStorage.setItem('CACHE_AGENCES_VENTE', agencesJson);
        localStorage.setItem('CACHE_STOCKS_VENTE', stocksJson);
        localStorage.setItem('LAST_SYNC_VENTE', new Date().toISOString());
    },
    getCache: function () {
        return JSON.stringify({
            clients: localStorage.getItem('CACHE_CLIENTS_VENTE'),
            agences: localStorage.getItem('CACHE_AGENCES_VENTE'),
            stocks: localStorage.getItem('CACHE_STOCKS_VENTE')
        });
    }
};