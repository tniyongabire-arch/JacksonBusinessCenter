window.JacksonFullOffline = {
    downloadAll: function (data) {
        try {
            console.log('downloadAll called', data);
            localStorage.setItem('JACKSON_FULL_CACHE', JSON.stringify(data));
            localStorage.setItem('TABLE_FOURNISSEURS', JSON.stringify(data.fournisseurs || []));
            localStorage.setItem('TABLE_STOCK', JSON.stringify(data.stockEntrepot || []));

            // ✅ NOUVEAU - Bika na clés Vente.razor irondera, kugira OFFLINE ikore
            if (data.clients) localStorage.setItem('CACHE_CLIENTS_VENTE', JSON.stringify(data.clients));
            if (data.agences) localStorage.setItem('CACHE_AGENCES_VENTE', JSON.stringify(data.agences));
            if (data.stockEntrepot) localStorage.setItem('CACHE_STOCKS_VENTE', JSON.stringify(data.stockEntrepot));
            if (data.agenceStocks) localStorage.setItem('CACHE_STOCKS_VENTE', JSON.stringify(data.agenceStocks));
            if (data.dettes) localStorage.setItem('CACHE_DETTES_VENTE', JSON.stringify(data.dettes));

            localStorage.setItem('LAST_SYNC', new Date().toISOString());
            localStorage.setItem('LAST_SYNC_VENTE', new Date().toISOString());
            alert('✅ Téléchargé: ' + (data.fournisseurs?.length || 0) + ' fournisseurs');
            return true;
        } catch (e) {
            console.error(e);
            alert('❌ Erreur: ' + e.message);
            return false;
        }
    },

    // ✅ CORRIGÉ - Soma vraies queues, ntusubize [] buri gihe
    getQueues: function () {
        function load(key) {
            try {
                var v = localStorage.getItem(key);
                return v ? JSON.parse(v) : [];
            } catch (e) { return []; }
        }
        return {
            vente: load('queue_ventes_v2'),
            entrepot: load('queue_entrepot'),
            agence: load('queue_agence')
        };
    },

    isOnline: function () { return navigator.onLine; },

    // ✅ NOUVEAU - Kugira OfflineIndicator ikore
    onStatusChange: function (dotNetRef) {
        function notify() {
            try { dotNetRef.invokeMethodAsync('OnStatusChange', navigator.onLine); } catch (e) {}
        }
        window.addEventListener('online', notify);
        window.addEventListener('offline', notify);
        notify();
    }
};

// ✅ Alias - Blazor irondera JacksonOffline
window.JacksonOffline = window.JacksonFullOffline;