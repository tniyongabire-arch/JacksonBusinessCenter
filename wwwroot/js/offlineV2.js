window.OfflineV2 = {
    // Mode par page - buri page ifise mode yayo
    setMode: (mode, page) => {
        const key = page ? 'APP_MODE_' + page : 'APP_MODE_VENTE';
        localStorage.setItem(key, mode);
    },
    getMode: (page) => {
        const key = page ? 'APP_MODE_' + page : 'APP_MODE_VENTE';
        return localStorage.getItem(key) || 'ONLINE';
    },
    
    // Cache générique
    saveCache: (key, data) => localStorage.setItem(key, JSON.stringify(data)),
    loadCache: (key) => {
        try { return JSON.parse(localStorage.getItem(key) || 'null'); }
        catch { return null; }
    },
    
    // Queue générique
    saveQueue: (key, list) => localStorage.setItem(key, JSON.stringify(list)),
    loadQueue: (key) => {
        try { return JSON.parse(localStorage.getItem(key) || '[]'); }
        catch { return []; }
    },
    
    // Générateur ID - Anti-duplication
    genNumero: (prefix) => {
        prefix = prefix || 'FAC';
        return prefix + '-OFF-' + Date.now() + '-' + Math.floor(Math.random()*900+100);
    }
}