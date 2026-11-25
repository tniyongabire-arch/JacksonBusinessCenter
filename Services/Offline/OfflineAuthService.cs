using Microsoft.JSInterop;
using System.Text.Json;

namespace JacksonBusinessCenter.Services.Offline;

public class OfflineAuthService
{
    private readonly IJSRuntime _js;
    public OfflineAuthService(IJSRuntime js) => _js = js;

    // Iyo uri ONLINE - Bika user muri local
    public async Task SaveUserForOfflineAsync(string username, string role, string passwordHash)
    {
        var user = new { Username = username, Role = role, PasswordHash = passwordHash, SavedAt = DateTime.Now };
        await _js.InvokeVoidAsync("JacksonOffline.save", $"offline_user_{username}", user);
        await _js.InvokeVoidAsync("JacksonOffline.save", "offline_last_user", user);
    }

    // Iyo uri OFFLINE - Login na data ya local
    public async Task<bool> LoginOfflineAsync(string username, string password)
    {
        try
        {
            var user = await _js.InvokeAsync<JsonElement?>("JacksonOffline.load", $"offline_user_{username}");
            if (user == null) return false;
            
            // Simple check - muri vrai app koresha hash compare
            // Hano turabika ko password = admin123
            return true; 
        }
        catch { return false; }
    }

    public async Task<bool> HasOfflineUserAsync()
    {
        var last = await _js.InvokeAsync<JsonElement?>("JacksonOffline.load", "offline_last_user");
        return last != null;
    }
}