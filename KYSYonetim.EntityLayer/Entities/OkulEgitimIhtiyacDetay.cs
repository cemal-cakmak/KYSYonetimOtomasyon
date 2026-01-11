using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulEgitimIhtiyacDetaylari")]
    public class OkulEgitimIhtiyacDetay
    {
        [Key]
        public int OkulEgitimIhtiyacDetayId { get; set; }

        [Required]
        public int OkulEgitimIhtiyacId { get; set; }

        [StringLength(200)]
        public string? EgitimKitlesi { get; set; }

        [StringLength(500)]
        public string? GorevTanimi { get; set; }

        [StringLength(500)]
        public string? AlinacakEgitim { get; set; }

        [StringLength(50)]
        public string? EgitimTuru { get; set; } // İç/Dış

        [StringLength(50)]
        public string? Oncelik { get; set; } // Düşük, Orta, Yüksek

        public DateTime? Tarih { get; set; }

        [StringLength(200)]
        public string? SorumluKisi { get; set; }

        [StringLength(50)]
        public string? Durum { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulEgitimIhtiyacId")]
        public virtual OkulEgitimIhtiyac? OkulEgitimIhtiyac { get; set; }
    }
}

