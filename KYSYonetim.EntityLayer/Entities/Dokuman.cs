using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("Dokumanlar")]
    public class Dokuman
    {
        [Key]
        public int DokumanId { get; set; }

        [Required]
        public int OkulId { get; set; }

        [Required]
        public int DokumanTipiId { get; set; }

        [Required]
        [StringLength(200)]
        public string DokumanAdi { get; set; }

        [StringLength(50)]
        public string? DokumanNo { get; set; }

        [StringLength(50)]
        public string? YayinNo { get; set; }

        public DateTime? YayinTarihi { get; set; }

        public DateTime? RevizyonTarihi { get; set; }

        [StringLength(10)]
        public string? RevizyonSayisi { get; set; }

        [StringLength(50)]
        public string? KurumKodu { get; set; }

        // İçerik (HTML formatında - rich text editor'den gelecek)
        [Column(TypeName = "nvarchar(MAX)")]
        public string? Icerik { get; set; }

        // Oluşturulan Word dosyası bilgileri
        [StringLength(500)]
        public string? DosyaYolu { get; set; }

        [StringLength(200)]
        public string? DosyaAdi { get; set; }

        public int? OlusturanKullaniciId { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        public bool SilindiMi { get; set; } = false;

        // Doküman Durumu: Taslak, OnayBekliyor, Onaylandi, Yayinda, Arşivlendi
        [StringLength(50)]
        public string Durum { get; set; } = "Taslak";

        // Onay bilgileri
        public int? OnaylayanKullaniciId { get; set; }
        public DateTime? OnayTarihi { get; set; }
        public DateTime? YayinaAlinmaTarihi { get; set; } // Yayına alınma tarihi (Durum = Yayinda olduğunda)

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }

        [ForeignKey("DokumanTipiId")]
        public virtual DokumanTipi? DokumanTipi { get; set; }

        [ForeignKey("OlusturanKullaniciId")]
        public virtual Kullanici? OlusturanKullanici { get; set; }

        [ForeignKey("OnaylayanKullaniciId")]
        public virtual Kullanici? OnaylayanKullanici { get; set; }
    }
}

