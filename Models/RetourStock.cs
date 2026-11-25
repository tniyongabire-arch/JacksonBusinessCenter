public class RetourStock
{
    public int Id { get; set; }
    public int AgenceId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Motif { get; set; } = string.Empty; // "Byangiritse" cyangwa "Si byo"
    public DateTime DateRetour { get; set; } = DateTime.Now;
}