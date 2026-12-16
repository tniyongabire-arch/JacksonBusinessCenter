using System;
using System.ComponentModel.DataAnnotations;

namespace JacksonBusinessCenter.Models
{
    public class HistoriquePaiement
    {
        [Key]
        public int Id { get; set; }
        public string NumeroFacture { get; set; } = "";
        public int ClientId { get; set; }
        public string ClientNom { get; set; } = "";
        public decimal TotalFacture { get; set; }
        public decimal MontantPaye { get; set; }
        public decimal ResteApres { get; set; }
        public string Mode { get; set; } = "";
        public string Bordereau { get; set; } = "";
        public DateTime DatePaiement { get; set; } = DateTime.Now;
    }
}