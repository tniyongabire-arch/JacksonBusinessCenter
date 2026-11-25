namespace JacksonBusinessCenter.Models;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = "System"; // Tuzayihindura nyuma igihe tuzashyiraho login
}