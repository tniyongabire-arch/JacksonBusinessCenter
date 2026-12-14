using System.ComponentModel.DataAnnotations.Schema;

namespace JacksonBusinessCenter.Models
{
    public class BillettageJournalier
    {
        public int Id { get; set; }
        public DateTime DateJour { get; set; } = DateTime.Today;
        public int AgenceId { get; set; }
        public string AgenceNom { get; set; } = "";
        public string Caissier { get; set; } = "";
        [Column("Billet10000")] public int B10000 { get; set; }
        [Column("Billet5000")] public int B5000 { get; set; }
        [Column("Billet2000")] public int B2000 { get; set; }
        [Column("Billet1000")] public int B1000 { get; set; }
        [Column("Billet500")] public int B500 { get; set; }
        [Column("Billet200")] public int B200 { get; set; }
        [Column("Billet100")] public int B100 { get; set; }
        public decimal MontantCash { get; set; }
        public decimal MontantMobileMoney { get; set; }
        public decimal MontantBanque { get; set; }
        public string Note { get; set; } = "";
        public DateTime DateCreation { get; set; } = DateTime.Now;

        public decimal TotalBillettage => B10000*10000 + B5000*5000 + B2000*2000 + B1000*1000 + B500*500 + B200*200 + B100*100;
        public decimal TotalGeneral => TotalBillettage + MontantCash + MontantMobileMoney + MontantBanque;
    }
}