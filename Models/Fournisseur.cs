using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JacksonBusinessCenter.Models
{
    public class Fournisseur
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string Nif { get; set; } = string.Empty;
        [NotMapped]
        public string NIF { get => Nif; set => Nif = value; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}