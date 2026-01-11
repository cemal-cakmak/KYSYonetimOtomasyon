using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("Basvurular")]
    public class Basvuru
    {
        [Key]
        public int BasvuruId { get; set; }

        [Required]
        public int OkulId { get; set; }

        [StringLength(50)]
        public string? BasvuruNo { get; set; }

        public DateTime BasvuruTarihi { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string Durum { get; set; } = "Beklemede"; // Beklemede, Onaylandı, Reddedildi

        [StringLength(1000)]
        public string? Notlar { get; set; }

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul Okul { get; set; }

        public virtual ICollection<OlusturulanDokuman> OlusturulanDokumanlar { get; set; } = new List<OlusturulanDokuman>();
        public virtual ICollection<BasvuruDurumLog> BasvuruDurumLoglar { get; set; } = new List<BasvuruDurumLog>();
    }
}

