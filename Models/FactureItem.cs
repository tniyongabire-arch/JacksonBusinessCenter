using System.ComponentModel.DataAnnotations;

namespace JacksonBusinessCenter.Models
{
    public class FactureItem
    {
        [Key]
        public int Id { get; set; }
        public int FactureId { get; set; }
        public int AgenceStockId { get; set; }
        public int Quantite { get; set; }
        public decimal PrixDeVente { get; set; }
    }
}