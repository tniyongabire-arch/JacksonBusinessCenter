using Microsoft.EntityFrameworkCore;
using JacksonBusinessCenter.Data;
using JacksonBusinessCenter.Components;
using JacksonBusinessCenter.Services;
using JacksonBusinessCenter.Services.Offline;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
   .AddInteractiveServerComponents();
builder.Services.AddMudServices();
builder.Services.AddScoped<UserSessionService>();
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ConnectivityService>();
builder.Services.AddScoped<OfflineStorageService>();
builder.Services.AddScoped<OfflineAuthService>();
builder.Services.AddScoped<OfflineStateService>();
builder.Services.AddScoped<JacksonBusinessCenter.Services.HoraireService>();

// 🆕 SESSION SERVEUR — kugira circuit ntipfe vuba, session igume
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddServerSideBlazor(options =>
{
    // ✅ MBERE: 5 min — circuit yapfa vuba, admin ahinduka Invité
    // ✅ UBU: 30 min — circuit iguma, session ntipfa kuri coupure gito / refresh
    options.DisconnectedCircuitRetentionPeriod = TimeSpan.FromMinutes(30);
    options.JSInteropDefaultCallTimeout = TimeSpan.FromSeconds(60);
    options.MaxBufferedUnacknowledgedRenderBatches = 10;
});
builder.Services.AddSignalR(o => {
    o.ClientTimeoutInterval = TimeSpan.FromSeconds(120);
    o.KeepAliveInterval = TimeSpan.FromSeconds(15);
});
var app = builder.Build();
// TEMP DEBUG - Affiche erreur DB detail
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

try
{
    using (var scope = app.Services.CreateScope())
    {
        var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
        using var db = dbFactory.CreateDbContext();
        db.Database.EnsureCreated();
        try {
            db.Database.ExecuteSqlRaw(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Clients')
                AND NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'AgenceId' AND Object_ID = Object_ID(N'Clients'))
                BEGIN ALTER TABLE Clients ADD AgenceId INT NOT NULL DEFAULT 1; END
            ");
        } catch {}
        try {
            db.Database.ExecuteSqlRaw(@"
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Utilisateurs')
                AND NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'AgenceId' AND Object_ID = Object_ID(N'Utilisateurs'))
                BEGIN ALTER TABLE Utilisateurs ADD AgenceId INT NOT NULL DEFAULT 1; END
            ");
        } catch {}
        if(!db.Utilisateurs.Any())
        {
            db.Utilisateurs.Add(new JacksonBusinessCenter.Models.Utilisateur 
            { 
                Username = "admin", 
                PasswordHash = "admin123",
                Password = "admin123",
                FullName = "Admin",
                Role = "Admin"
            });
            db.SaveChanges();
        }
    }
}
catch (Exception ex) { Console.WriteLine("Erreur Fix: " + ex.Message); }

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();
// 🆕 Session — IMBERE ya MapRazorComponents
app.UseSession();
app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();
app.Run();
