using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("DokumanOnayGecmisleri")]
    public class DokumanOnayGecmisi
    {
        [Key]
        public int LogId { get; set; }

        [Required]
        public int DokumanId { get; set; }

        [StringLength(50)]
        public string? EskiDurum { get; set; }

        [StringLength(50)]
        public string? YeniDurum { get; set; }

        public DateTime DegisiklikTarihi { get; set; } = DateTime.Now;

        [Required]
        public int KullaniciId { get; set; } // İşlemi yapan kullanıcı

        [StringLength(500)]
        public string? Aciklama { get; set; } // Onay/Red notu

        [StringLength(50)]
        public string? IslemTipi { get; set; } // Onayla, Reddet, Yayınla, Arşivle, İptal

        // Navigation Properties
        [ForeignKey("DokumanId")]
        public virtual Dokuman Dokuman { get; set; }

        [ForeignKey("KullaniciId")]
        public virtual Kullanici Kullanici { get; set; }
    }
}

