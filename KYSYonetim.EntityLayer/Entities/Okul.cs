using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("Okullar")]
    public class Okul
    {
        [Key]
        public int OkulId { get; set; }

        [Required]
        [StringLength(200)]
        public string OkulAdi { get; set; }

        [StringLength(50)]
        public string? KurumKodu { get; set; }

        public int? IlceId { get; set; }

        [StringLength(500)]
        public string? Adres { get; set; }

        [StringLength(20)]
        public string? Telefon { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        public int? CalisanSayisi { get; set; }

        [StringLength(100)]
        public string? MudurAdi { get; set; }

        [StringLength(100)]
        public string? MudurSoyadi { get; set; }

        [StringLength(100)]
        public string? KysTemsilcisi { get; set; } // PDF alt antet için KYS Temsilcisi adı

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public bool Durum { get; set; } = true;

        // Navigation Properties
        [ForeignKey("IlceId")]
        public virtual Ilce? Ilce { get; set; }

        public virtual ICollection<Basvuru> Basvurular { get; set; } = new List<Basvuru>();
        
        // Many-to-Many: Okulun erişebildiği şablonlar
        public virtual ICollection<DokumanSablonOkul> DokumanSablonOkullar { get; set; } = new List<DokumanSablonOkul>();
        
        // Okul Bilgileri Navigation Properties (1-1 ilişki)
        public virtual OkulFizikiYapi? OkulFizikiYapi { get; set; }
        public virtual OkulPersonelBilgisi? OkulPersonelBilgisi { get; set; }
        public virtual OkulIcPaydas? OkulIcPaydas { get; set; }
        public virtual OkulDisPaydas? OkulDisPaydas { get; set; }
        public virtual OkulİSGAlan? OkulİSGAlan { get; set; }
        public virtual OkulYasalSartlar? OkulYasalSartlar { get; set; }
        public virtual OkulIcDisHususIzleme? OkulIcDisHususIzleme { get; set; }
        public virtual OkulIcDisHususDegerlendirme? OkulIcDisHususDegerlendirme { get; set; }
        public virtual OkulIcPaydasAnket? OkulIcPaydasAnket { get; set; }
        public virtual OkulDisPaydasAnket? OkulDisPaydasAnket { get; set; }
        public virtual OkulIlgiliTarafAnalizi? OkulIlgiliTarafAnalizi { get; set; }
        public virtual OkulRiskDegerlendirme? OkulRiskDegerlendirme { get; set; }
        public virtual OkulDegisiklikDegerlendirme? OkulDegisiklikDegerlendirme { get; set; }
        public virtual OkulKaynakPlanlama? OkulKaynakPlanlama { get; set; }
        public virtual OkulEkipmanEnvanteri? OkulEkipmanEnvanteri { get; set; }
        public virtual OkulEgitimIhtiyac? OkulEgitimIhtiyac { get; set; }
        public virtual OkulIletisim? OkulIletisim { get; set; }
        public virtual OkulDokumanKayitListesi? OkulDokumanKayitListesi { get; set; }
        public virtual OkulTatbikat? OkulTatbikat { get; set; }
        public virtual OkulUygunsuzluk? OkulUygunsuzluk { get; set; }
    }
}

