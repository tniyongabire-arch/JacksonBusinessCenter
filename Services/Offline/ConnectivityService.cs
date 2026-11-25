using Microsoft.JSInterop;

namespace JacksonBusinessCenter.Services.Offline;

public class ConnectivityService
{
    private readonly IJSRuntime _js;
    public bool IsOnline { get; private set; } = true;
    public event Action<bool>? OnChange;

    public ConnectivityService(IJSRuntime js) => _js = js;

    public async Task InitAsync()
    {
        try
        {
            IsOnline = await _js.InvokeAsync<bool>("JacksonOffline.isOnline");
        }
        catch { IsOnline = true; }
    }

    public async Task WatchAsync(DotNetObjectReference<ConnectivityService> dotNetRef)
    {
        try { await _js.InvokeVoidAsync("JacksonOffline.onStatusChange", dotNetRef); } catch {}
    }

    [JSInvokable]
    public void OnStatusChanged(bool online)
    {
        if(IsOnline!= online)
        {
            IsOnline = online;
            OnChange?.Invoke(online);
            Console.WriteLine($"[CONNECTIVITY] {(online? "ONLINE" : "OFFLINE")}");
        }
    }
}