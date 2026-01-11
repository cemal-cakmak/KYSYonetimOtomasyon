using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("Sablonlar")]
    public class Sablon
    {
        [Key]
        public int SablonId { get; set; }

        [Required]
        [StringLength(200)]
        public string SablonAdi { get; set; }

        [StringLength(500)]
        public string? SablonDosyaYolu { get; set; }

        [StringLength(50)]
        public string? SablonTipi { get; set; } // Prosedur, Dokuman, Form

        [StringLength(1000)]
        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<DinamikAlan> DinamikAlanlar { get; set; } = new List<DinamikAlan>();
        public virtual ICollection<OlusturulanDokuman> OlusturulanDokumanlar { get; set; } = new List<OlusturulanDokuman>();
    }
}

