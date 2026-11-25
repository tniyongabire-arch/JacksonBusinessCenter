namespace JacksonBusinessCenter.Models;

public class AuditTrail
{
    public int Id { get; set; }
    public string UserId { get; set; } = "System";
    public string Action { get; set; } = string.Empty; // Create, Update, Delete
    public string TableName { get; set; } = string.Empty;
    public int RecordId { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
}