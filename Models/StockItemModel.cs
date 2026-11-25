using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JacksonBusinessCenter.Models
{
    [Table("StockEntrepots")]
    public class StockItemModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        // Ongeraho iyi NotMapped cyangwa Property isanzwe kugira ngo CategoryId iboneke
        [NotMapped]
        public string CategoryId
        {
            get => Category;
            set => Category = value ?? string.Empty;
        }

        public int FournisseurId { get; set; }

        [ForeignKey("FournisseurId")]
        public virtual Fournisseur? Fournisseur { get; set; }

        [NotMapped]
        public string FournisseurName
        {
            get => Fournisseur?.Name ?? string.Empty;
            set
            {
                if (Fournisseur != null) Fournisseur.Name = value;
            }
        }

        public int StockQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }

        [NotMapped]
        public decimal TotalPrice => PurchasePrice * StockQuantity;

        [Column(TypeName = "decimal(18,2)")]
        public decimal SellingPrice { get; set; }

        public int MinStockAlert { get; set; }
        public int QteAlerte { get; set; }
        public DateTime ManualDateTime { get; set; } = DateTime.Now;
        public int? DepotId { get; set; }
public string LocationType { get; set; } = "ENTREPOT"; // ENTREPOT ou DEPOT
public Depot? Depot { get; set; }
    }
}