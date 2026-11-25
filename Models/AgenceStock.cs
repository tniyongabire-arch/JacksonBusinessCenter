using System.ComponentModel.DataAnnotations;

namespace JacksonBusinessCenter.Models
{
    public class AgenceStock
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

        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}