using System.ComponentModel.DataAnnotations;

namespace JacksonBusinessCenter.Models
{
    public class StockHistorique
    {
        [Key]
        public int Id { get; set; }

        public string TypeAction { get; set; } = string.Empty;
        public string AgenceName { get; set; } = string.Empty;
        public string FournisseurName { get; set; } = string.Empty; // Twongeyeho hano kugira ngo ikosa rishire
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int MinStockAlert { get; set; } = 0; // Twongeyeho hano kugira ngo ikosa rishire
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime DateAction { get; set; } = DateTime.Now; // Hemejwe DateAction
    }
}