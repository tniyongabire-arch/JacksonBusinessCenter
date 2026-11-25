using System.ComponentModel.DataAnnotations;

namespace JacksonBusinessCenter.Models
{
    public class Agence
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de l'agence est obligatoire !")]
        public string Name { get; set; } = string.Empty;

        public string? Location { get; set; } // Aho iherereye (Ex: Bujumbura, Ngozi...)
        public string? Responsable { get; set; } // Umuntu uyiyobora
        public string? Telephone { get; set; } // Numero ya telefone

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}