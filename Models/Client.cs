using System.ComponentModel.DataAnnotations;

namespace JacksonBusinessCenter.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Amazina y'umukiriya ni ngombwa.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Numero ya telefone ni ngombwa.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "NIF ni ngombwa.")]
        public string Nif { get; set; } = string.Empty;

        [Required(ErrorMessage = "Aderesi ni ngombwa.")]
        public string Address { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int AgenceId { get; set; }
    }
}