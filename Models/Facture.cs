using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JacksonBusinessCenter.Models
{
    public class Facture
    {
        [Key]
        public int Id { get; set; }

        public string NumeroFacture { get; set; } = string.Empty;

        public int ClientId { get; set; }
        public Client? Client { get; set; }

        public int AgenceId { get; set; }

        public DateTime DateFacture { get; set; } = DateTime.Now;

        public decimal TotalMontant { get; set; }

        public bool EstDette { get; set; }

        public bool EstAnnule { get; set; } = false;
        public string? AnnulePar
        {
            get; set;
        }

        // ONGERAMO IYI PROPERTY HANO NYAYO:
        public string? CreatedBy { get; set; } = string.Empty;

        public string QrCodeData { get; set; } = string.Empty;

        public List<FactureItem> FactureItems { get; set; } = new();
    }
}