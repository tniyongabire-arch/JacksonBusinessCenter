using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JacksonBusinessCenter.Models
{
    public class FactureEntree
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NumeroFacture { get; set; } = string.Empty;

        public DateTime DateFacture { get; set; } = DateTime.Now;

        // Amakuru ya Vendeur (Uwakoze Facture)
        public int VendeurId { get; set; }
        public string VendeurName { get; set; } = string.Empty;
        public string VendeurNIF { get; set; } = string.Empty;
        public string VendeurPhone { get; set; } = string.Empty;
        public string VendeurAddress { get; set; } = string.Empty;
        public string VendeurEmail { get; set; } = string.Empty;

        public decimal TotalMontantFBU { get; set; }
        public decimal MontantPaye { get; set; }
        public decimal ResteAPayer { get; set; }

        public bool IsCancelled { get; set; } = false;
        public string? MotifAnnulation { get; set; }

        // FIX - Ongeramo = string.Empty kugira ngo warning iveho
        public string CreatedByUserName { get; set; } = string.Empty;

        // === DEPOTS - AHA NIHO BIGOMBA KUBA - muri FactureEntree, SINO muri Ligne ===
        public string DestinationType { get; set; } = "ENTREPOT";
        public int? DepotId { get; set; }
        [ForeignKey("DepotId")]
        public Depot? Depot { get; set; }

        public List<LigneFactureEntree> Lignes { get; set; } = new();
    }

    public class LigneFactureEntree
    {
        [Key]
        public int Id { get; set; }
        public int FactureEntreeId { get; set; }
        public FactureEntree? FactureEntree { get; set; }

        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;

        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        // Amakuru ya Fournisseur (Wazanye ibicuruzwa)
        public int FournisseurId { get; set; }
        public string FournisseurName { get; set; } = string.Empty;
        public string FournisseurNIF { get; set; } = string.Empty;
        public string FournisseurAddress { get; set; } = string.Empty;
        public string FournisseurEmail { get; set; } = string.Empty;
        public string FournisseurPhone { get; set; } = string.Empty;

        public int Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }

        // === YAKUWEHO HANO - yari itari mu class nyakuri ===
        // DestinationType / DepotId / Depot zari hano, zimuriwe muri FactureEntree hejuru
    }
}
