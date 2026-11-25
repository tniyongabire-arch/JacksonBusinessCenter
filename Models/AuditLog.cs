using System;
using System.ComponentModel.DataAnnotations;

namespace JacksonBusinessCenter.Models
{
    public class AuditLog
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string ActionType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}