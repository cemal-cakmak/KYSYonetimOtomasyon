using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulİSGAlanlari")]
    public class OkulİSGAlan
    {
        [Key]
        public int OkulİSGAlanId { get; set; }

        [Required]
        public int OkulId { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }

        public virtual ICollection<OkulİSGAlanRiskliAlan> RiskliAlanlar { get; set; } = new List<OkulİSGAlanRiskliAlan>();
        public virtual ICollection<OkulİSGAlanAcilDurum> AcilDurumlar { get; set; } = new List<OkulİSGAlanAcilDurum>();
        public virtual ICollection<OkulİSGAlanIlkyardimci> Ilkyardimcilar { get; set; } = new List<OkulİSGAlanIlkyardimci>();
    }
}

