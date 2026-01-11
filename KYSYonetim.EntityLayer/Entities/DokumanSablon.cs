using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("DokumanSablonlari")]
    public class DokumanSablon
    {
        [Key]
        public int SablonId { get; set; }

        [Required]
        [StringLength(200)]
        public string SablonAdi { get; set; }

        [StringLength(500)]
        public string? Aciklama { get; set; }

        [Required]
        public int DokumanTipiId { get; set; }

        // Şablon içeriği (HTML formatında - rich text editor'den gelecek)
        [Column(TypeName = "nvarchar(MAX)")]
        public string? Icerik { get; set; }

        // Şablon için varsayılan değerler
        [StringLength(50)]
        public string? VarsayilanDokumanNo { get; set; }

        [StringLength(50)]
        public string? VarsayilanYayinNo { get; set; }

        [StringLength(50)]
        public string? VarsayilanKurumKodu { get; set; }

        public int? OlusturanKullaniciId { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        public bool AktifMi { get; set; } = true;

        public bool SilindiMi { get; set; } = false;

        // Navigation Properties
        [ForeignKey("DokumanTipiId")]
        public virtual DokumanTipi? DokumanTipi { get; set; }

        [ForeignKey("OlusturanKullaniciId")]
        public virtual Kullanici? OlusturanKullanici { get; set; }

        // Many-to-Many: Şablonun atandığı okullar
        // Eğer bu koleksiyon boşsa, şablon tüm okullar için geçerlidir (global)
        public virtual ICollection<DokumanSablonOkul> DokumanSablonOkullar { get; set; } = new List<DokumanSablonOkul>();
    }
}

