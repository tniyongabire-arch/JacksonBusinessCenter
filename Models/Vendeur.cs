using System.ComponentModel.DataAnnotations;

namespace JacksonBusinessCenter.Models
{
    public class Vendeur
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Izina rirakenewe")]
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        public string? NIF { get; set; } = string.Empty;
        public string? RC { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true; // ✅ ONGEYE — ni yo yari ibuze
    }
}