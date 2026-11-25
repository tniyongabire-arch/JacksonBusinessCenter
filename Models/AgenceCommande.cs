using System;
using System.ComponentModel.DataAnnotations;

namespace JacksonBusinessCenter.Models
{
    public class AgenceCommande
    {
        [Key]
        public int Id { get; set; }

        public int AgenceId { get; set; }
        public string AgenceName { get; set; } = string.Empty;

        public int StockEntrepotId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;

        public int Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string? Fournisseur { get; set; }

        // Twongewemo UserName kugira ngo ihuze neza na Page y'Amateka (Historique)
        public string? UserName { get; set; }

        public string Status { get; set; } = "En Attente"; // "En Attente", "Validée", "Annulée"
        public DateTime DateCommande { get; set; } = DateTime.Now;
    }
}