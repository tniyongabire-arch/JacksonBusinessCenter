using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JacksonBusinessCenter.Models
{
    public class FournisseurDette
    {
        [Key]
        public int Id { get; set; }

        public int FournisseurId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantPaye { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ResteAPayer { get; set; }

        public string StatutPaiement { get; set; } = string.Empty;

        public DateTime DateFacture { get; set; } = DateTime.Now;

        public string? Description { get; set; }
    }
}