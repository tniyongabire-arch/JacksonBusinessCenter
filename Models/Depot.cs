namespace JacksonBusinessCenter.Models;

public class Depot
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Code { get; set; } = "";
    public string? Adresse { get; set; }
    public string? Responsable { get; set; }
    public string? Telephone { get; set; }
    public bool EstActif { get; set; } = true;
    public DateTime DateCreation { get; set; } = DateTime.Now;
}
