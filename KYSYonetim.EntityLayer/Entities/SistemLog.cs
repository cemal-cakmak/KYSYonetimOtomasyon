using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("SistemLoglari")]
    public class SistemLog
    {
        [Key]
        public int LogId { get; set; }

        [Required]
        public int KullaniciId { get; set; }

        [StringLength(50)]
        public string? IslemTipi { get; set; } // DokumanOlustur, DokumanGuncelle, DokumanSil, DokumanOnayla, DokumanReddet, KullaniciGiris, KullaniciCikis, SistemOlayi

        [StringLength(200)]
        public string? IslemAdi { get; set; } // "DKM.01 El Kitabı oluşturuldu", "Doküman onaylandı", vb.

        [StringLength(500)]
        public string? Aciklama { get; set; } // Detaylı açıklama

        [StringLength(50)]
        public string? Modul { get; set; } // Dokuman, Basvuru, Kullanici, Sistem, vb.

        [StringLength(50)]
        public string? EntityTipi { get; set; } // Dokuman, Basvuru, Kullanici, vb.

        public int? EntityId { get; set; } // İlgili entity'nin ID'si (DokumanId, BasvuruId, vb.)

        [StringLength(100)]
        public string? IpAdresi { get; set; }

        [StringLength(500)]
        public string? UserAgent { get; set; }

        public DateTime IslemTarihi { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string? Durum { get; set; } // Basarili, Hata, Uyari

        [StringLength(1000)]
        public string? HataMesaji { get; set; } // Hata durumunda hata mesajı

        // Eski ve yeni değerler (JSON formatında saklanabilir)
        [Column(TypeName = "nvarchar(MAX)")]
        public string? EskiDeger { get; set; } // Değişiklik öncesi değer (JSON)

        [Column(TypeName = "nvarchar(MAX)")]
        public string? YeniDeger { get; set; } // Değişiklik sonrası değer (JSON)

        // Navigation Properties
        [ForeignKey("KullaniciId")]
        public virtual Kullanici Kullanici { get; set; }
    }
}

