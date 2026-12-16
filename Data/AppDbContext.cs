using Microsoft.EntityFrameworkCore;
using JacksonBusinessCenter.Models;

namespace JacksonBusinessCenter.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<StockHistorique> StockHistoriques { get; set; }
    public DbSet<StockItemModel> StockEntrepots { get; set; }
    public DbSet<Fournisseur> Fournisseurs { get; set; } 
    public DbSet<AgenceStock> AgenceStocks { get; set; }
    public DbSet<AuditTrail> AuditTrails { get; set; }
    public DbSet<Agence> Agences { get; set; }
    public DbSet<AgenceCommande> AgenceCommandes { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Facture> Factures { get; set; }
    public DbSet<FactureItem> FactureItems { get; set; }
    public DbSet<Utilisateur> Utilisateurs { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Vendeur> Vendeurs { get; set; }
    public DbSet<FactureEntree> FacturesEntrees { get; set; }
    public DbSet<LigneFactureEntree> LignesFacturesEntrees { get; set; }
    public DbSet<Depense> Depenses { get; set; }
public DbSet<BeneficeMensuel> BeneficesMensuels { get; set; }
public DbSet<DepenseHistorique> DepenseHistoriques { get; set; }
public DbSet<Depot> Depots { get; set; }
public DbSet<BillettageJournalier> Billettages { get; set; }
public DbSet<HistoriquePaiement> HistoriquePaiements { get; set; }

    // 🔥 FIX .NET 10 - Decimal zose 18,2 automatique - Nta warning
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<decimal?>().HavePrecision(18, 2);
    }
}