using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OTOMATIKALANLAR")]
    public class OtomatikAlan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OkulId { get; set; } // Her okul için bir kayıt

        // Otomatik doldurulacak alanlar (placeholder değerleri)
        [StringLength(200)]
        public string? OkulAdi { get; set; } // {OkulAdi} için değer

        [StringLength(100)]
        public string? MudurAdi { get; set; } // {MudurAdi} için değer

        [StringLength(100)]
        public string? MudurSoyadi { get; set; } // {MudurSoyadi} için değer

        [StringLength(100)]
        public string? IlceAdi { get; set; } // {IlceAdi} için değer

        [StringLength(200)]
        public string? Kaymakamlik { get; set; } // {Kaymakamlik} için değer (örn: "Altınordu KAYMAKAMLIĞI")

        [StringLength(50)]
        public string? KurumKodu { get; set; } // {KurumKodu} için değer

        [StringLength(500)]
        public string? OkulAdres { get; set; } // {OkulAdres} için değer

        [StringLength(20)]
        public string? Telefon { get; set; } // {Telefon} için değer

        [StringLength(100)]
        public string? Email { get; set; } // {Email} için değer

        [StringLength(200)]
        public string? DokumanAdi { get; set; } // {DokumanAdi} için değer

        [StringLength(200)]
        public string? KYSTemsilcisi { get; set; } // {KYSTemsilcisi} için değer

        // Logo bilgisi
        [StringLength(500)]
        public string? LogoYolu { get; set; } // Logo dosya yolu

        // Tarih alanları (string olarak tutulacak, format: dd.MM.yyyy)
        [StringLength(50)]
        public string? Tarih { get; set; } // {Tarih} için değer (bugünün tarihi otomatik)

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }
    }
}

