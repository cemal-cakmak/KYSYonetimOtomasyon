using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("BasvuruDurumLoglar")]
    public class BasvuruDurumLog
    {
        [Key]
        public int LogId { get; set; }

        [Required]
        public int BasvuruId { get; set; }

        [StringLength(50)]
        public string? EskiDurum { get; set; }

        [StringLength(50)]
        public string? YeniDurum { get; set; }

        public DateTime DegisiklikTarihi { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? Kullanici { get; set; }

        [StringLength(500)]
        public string? Aciklama { get; set; }

        // Navigation Properties
        [ForeignKey("BasvuruId")]
        public virtual Basvuru Basvuru { get; set; }
    }
}

