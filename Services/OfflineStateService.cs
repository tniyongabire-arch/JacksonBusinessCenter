using Microsoft.JSInterop;
using System.Text.Json;

namespace JacksonBusinessCenter.Services
{
    public class OfflineStateService : IAsyncDisposable
    {
        private readonly IJSRuntime _js;
        private DotNetObjectReference<OfflineStateService>? _ref;
        public bool IsOnline { get; private set; } = true;
        public event Action<bool>? OnStatusChanged;
        public const string QUEUE_KEY = "jackson_offline_factures";

        public OfflineStateService(IJSRuntime js) => _js = js;

        public async Task InitAsync()
        {
            try 
            { 
                _ref = DotNetObjectReference.Create(this);
                // V2: onStatusChange + isOnline
                await _js.InvokeVoidAsync("JacksonOffline.onStatusChange", _ref);
                IsOnline = await _js.InvokeAsync<bool>("JacksonOffline.isOnline");
            }
            catch { IsOnline = true; }
        }

        [JSInvokable("OnStatusChanged")]
        public Task OnStatusChangedInternal(bool online)
        {
            IsOnline = online;
            OnStatusChanged?.Invoke(online);
            return Task.CompletedTask;
        }
        
        // Compatibilité na V2 yahamagara OnOnline / OnOffline
        [JSInvokable("OnOnline")]
        public Task OnOnline() => OnStatusChangedInternal(true);
        
        [JSInvokable("OnOffline")]
        public Task OnOffline() => OnStatusChangedInternal(false);

        // V2 API: load / save / remove
        public async Task SaveFactureOfflineAsync(object data)
        {
            var existingJson = await _js.InvokeAsync<object?>("JacksonOffline.load", QUEUE_KEY);
            List<object> list = new();
            if(existingJson != null) {
                var jsonStr = JsonSerializer.Serialize(existingJson);
                list = JsonSerializer.Deserialize<List<object>>(jsonStr) ?? new();
            }
            list.Add(data);
            await _js.InvokeVoidAsync("JacksonOffline.save", QUEUE_KEY, list);
        }

        public async Task ClearQueueAsync() => await _js.InvokeVoidAsync("JacksonOffline.remove", QUEUE_KEY);

        public async ValueTask DisposeAsync()
        {
            _ref?.Dispose();
        }
    }
}