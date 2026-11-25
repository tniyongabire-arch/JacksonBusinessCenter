using System.ComponentModel.DataAnnotations;

namespace JacksonBusinessCenter.Models
{
    public enum TypeDepense
    {
        MENSUEL_RECCURENT,  // Loyer, salaire, etc. - Une fois pour toute - Auto chaque mois
        PONCTUEL           // Depense du jour - Saisie normale
    }

    public class Depense
    {
        [Key]
        public int Id { get; set; }
        
        public int AgenceId { get; set; }
        public Agence? Agence { get; set; }

        public TypeDepense Type { get; set; } = TypeDepense.PONCTUEL;

        [Required]
        public string Description { get; set; } = string.Empty; // Loyer, Electricité, Transport...

        public decimal Montant { get; set; }

        public DateTime DateDepense { get; set; } = DateTime.Now;

        // Pour MENSUEL_RECCURENT - Enregistré une fois pour toute
        public bool EstRecurrent { get; set; } = false;
        public bool Actif { get; set; } = true; // Si false, ne plus déduire

        // Pour calcul benefice automatique
        public int Mois { get; set; } = DateTime.Now.Month;
        public int Annee { get; set; } = DateTime.Now.Year;

        public string CreatedBy { get; set; } = string.Empty;
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Note
        public string? Note { get; set; }
    }

    // Table pour benefice mensuel avec deduction auto
    public class BeneficeMensuel
    {
        [Key]
        public int Id { get; set; }
        public int AgenceId { get; set; }
        public Agence? Agence { get; set; }
        public int Mois { get; set; }
        public int Annee { get; set; }
        
        public decimal TotalVentes { get; set; }
        public decimal TotalAchats { get; set; }
        public decimal BeneficeBrut { get; set; } // Ventes - Achats
        
        public decimal TotalDepensesRecurrentes { get; set; } // Loyer etc auto
        public decimal TotalDepensesPonctuelles { get; set; } // Du jour
        
        public decimal BeneficeNet { get; set; } // Brut - Depenses
        
        public DateTime DateCalcul { get; set; } = DateTime.Now;
    }
    // Historique automatique - Invisible - Auto save
public class DepenseHistorique
{
    [Key]
    public int Id { get; set; }
    public int DepenseId { get; set; } // Depense originale
    public int AgenceId { get; set; }
    public string Action { get; set; } = ""; // CREATE, UPDATE, DELETE, TOGGLE
    public TypeDepense Type { get; set; }
    public string Description { get; set; } = "";
    public decimal Montant { get; set; }
    public string CreatedBy { get; set; } = ""; // Ninde yakoze
    public string? OldValue { get; set; } // Valeur avant
    public string? NewValue { get; set; } // Valeur après
    public DateTime DateAction { get; set; } = DateTime.Now;
    public string? IpAddress { get; set; }
    public string? Details { get; set; }
}
}