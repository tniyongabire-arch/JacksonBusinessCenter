using Microsoft.JSInterop;
using System.Text.Json;

namespace JacksonBusinessCenter.Services
{
    public class UserSessionService
    {
        // ⚠️ GARDÉS POUR COMPATIBILITÉ (code ancien qui les lit) — MAIS NE PLUS LES UTILISER.
        // La session réelle est INSTANCE (par utilisateur / par circuit), pas static.
        // Ne jamais lire StaticRole/StaticUsername pour décider du rôle : utiliser GetEffectiveRole().
        public static string StaticRole = "";
        public static string StaticUsername = "";
        public static int StaticAgenceId = 0;
        public static int StaticId = 0;

        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
        public int AgenceId { get; set; } = 0;
        public bool IsAuthenticated { get; set; } = false;
        public bool IsOfflineMode { get; set; } = false;

        public event Action? OnChange;

        private const string KEY = "JBC_USER_SESSION_V1";

        // Hamagara iyi nyuma ya Login (muri Login.razor)
        public async Task SaveToStorageAsync(IJSRuntime js)
        {
            try
            {
                var json = JsonSerializer.Serialize(new { Id, Username, FullName, Role, AgenceId, IsOfflineMode });
                await js.InvokeVoidAsync("localStorage.setItem", KEY, json);
            }
            catch { }
        }

        public async Task ClearStorageAsync(IJSRuntime js)
        {
            try { await js.InvokeVoidAsync("localStorage.removeItem", KEY); } catch { }
        }

        // Hamagara iyi muri MainLayout OnAfterRenderAsync
        public async Task<bool> LoadFromStorageAsync(IJSRuntime js)
        {
            if (IsAuthenticated && !string.IsNullOrEmpty(Username)) return true;
            try
            {
                var json = await js.InvokeAsync<string?>("localStorage.getItem", KEY);
                if (string.IsNullOrWhiteSpace(json)) return false;
                var data = JsonSerializer.Deserialize<StoredUser>(json);
                if (data == null || string.IsNullOrWhiteSpace(data.Username)) return false;
                Id = data.Id;
                Username = data.Username ?? "";
                FullName = data.FullName ?? data.Username ?? "";
                Role = data.Role ?? "";
                AgenceId = data.AgenceId;
                IsOfflineMode = data.IsOfflineMode;
                IsAuthenticated = true;
                OnChange?.Invoke();
                return true;
            }
            catch { return false; }
        }

        private class StoredUser
        {
            public int Id { get; set; }
            public string? Username { get; set; }
            public string? FullName { get; set; }
            public string? Role { get; set; }
            public int AgenceId { get; set; }
            public bool IsOfflineMode { get; set; }
        }

        public void Login(Models.Utilisateur user)
        {
            Id = user.Id;
            Username = user.Username ?? "";
            FullName = user.FullName ?? user.Username ?? "";
            Role = user.Role ?? "";
            AgenceId = user.AgenceId;
            IsAuthenticated = true;
            IsOfflineMode = false;
            // ❌ NE PLUS ÉCRIRE DANS LES STATICS — chaque utilisateur a sa propre instance
            OnChange?.Invoke();
            Console.WriteLine($"[LOGIN ONLINE] {Username} Role={Role}");
        }

        // 🔴 OFFLINE LOGIN
        public void LoginOffline(string username, string role, string fullName)
        {
            Id = 999;
            Username = username;
            FullName = !string.IsNullOrEmpty(fullName) ? fullName : username;
            Role = !string.IsNullOrEmpty(role) ? role : "Admin";
            AgenceId = AgenceId > 0 ? AgenceId : 1;
            IsAuthenticated = true;
            IsOfflineMode = true;
            OnChange?.Invoke();
            Console.WriteLine($"[LOGIN OFFLINE] {Username} Role={Role} Mode=OFFLINE");
        }

        // 🔴 OFFLINE na data ivuye muri localStorage
        public void LoginOfflineFromCache(string username, string fullName, string role, int agenceId = 0)
        {
            Id = Id > 0 ? Id : 999;
            Username = username;
            FullName = fullName;
            Role = role;
            AgenceId = agenceId > 0 ? agenceId : AgenceId;
            IsAuthenticated = true;
            IsOfflineMode = true;
            OnChange?.Invoke();
            Console.WriteLine($"[LOGIN OFFLINE CACHE] {Username} Role={Role}");
        }

        // ✅ INSTANCE gusa — nta static. Niyo fix ya "admin ahinduka umuntu wundi".
        public string GetEffectiveRole()
        {
            return Role ?? "";
        }

        public string GetEffectiveUsername()
        {
            return Username ?? "";
        }

        public int GetEffectiveAgenceId()
        {
            return AgenceId;
        }

        public void Logout()
        {
            Id = 0;
            Username = "";
            FullName = "";
            Role = "";
            AgenceId = 0;
            IsAuthenticated = false;
            IsOfflineMode = false;
            // ❌ NE PLUS TOUCHER AUX STATICS
            OnChange?.Invoke();
            Console.WriteLine("[LOGOUT]");
        }
    }
}
