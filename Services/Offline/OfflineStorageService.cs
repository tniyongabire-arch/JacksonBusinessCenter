using Microsoft.JSInterop;
using System.Text.Json;

namespace JacksonBusinessCenter.Services.Offline;

public class OfflineStorageService
{
    private readonly IJSRuntime _js;
    public OfflineStorageService(IJSRuntime js) => _js = js;

    // P1 IHUTA
    public Task SaveClientsAsync<T>(T data) => SaveAsync("offline_clients_P1", data);
    public Task SaveVentesAsync<T>(T data) => SaveAsync("offline_ventes_P1", data);
    public Task SaveStockAsync<T>(T data) => SaveAsync("offline_stock_P1", data);

    // P2
    public Task SaveCommandesAsync<T>(T data) => SaveAsync("offline_commandes_P2", data);

    // P3
    public Task SaveRapportsAsync<T>(T data) => SaveAsync("offline_rapports_P3", data);

    private async Task SaveAsync<T>(string key, T data)
    {
        try { await _js.InvokeVoidAsync("JacksonOffline.save", key, data); }
        catch { /* offline JS not loaded */ }
    }

    public async Task<T?> LoadAsync<T>(string key)
    {
        try { return await _js.InvokeAsync<T?>("JacksonOffline.load", key); }
        catch { return default; }
    }

    // NOUVEAU - Pour Sync
    public async Task<List<SyncItem>> GetQueueAsync()
    {
        return await LoadAsync<List<SyncItem>>("sync_queue") ?? new();
    }

    public async Task ClearQueueAsync()
    {
        await SaveAsync("sync_queue", new List<SyncItem>());
    }

    // Queue for sync
    public async Task AddToSyncQueueAsync(string table, object data, int priority)
    {
        var queue = await LoadAsync<List<SyncItem>>("sync_queue") ?? new();
        queue.Add(new SyncItem { Table = table, Data = JsonSerializer.Serialize(data), Priority = priority, Date = DateTime.Now });
        await SaveAsync("sync_queue", queue.OrderBy(q => q.Priority).ToList());
    }
}

public class SyncItem
{
    public string Table { get; set; } = "";
    public string Data { get; set; } = "";
    public int Priority { get; set; } // 1=ihuta
    public DateTime Date { get; set; }
}