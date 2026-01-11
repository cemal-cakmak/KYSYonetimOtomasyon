using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulIcDisHususDegerlendirmeDetaylari")]
    public class OkulIcDisHususDegerlendirmeDetay
    {
        [Key]
        public int OkulIcDisHususDegerlendirmeDetayId { get; set; }

        [Required]
        public int OkulIcDisHususDegerlendirmeId { get; set; }

        [Required]
        [StringLength(200)]
        public string PaydasAdi { get; set; }

        [StringLength(100)]
        public string? PaydasTipi { get; set; }

        [StringLength(200)]
        public string? Etkisi { get; set; }

        [Range(1, 5)]
        public int? OnemDerecesi { get; set; } // 1-5 arası değer

        [StringLength(200)]
        public string? RiskFirsat { get; set; }

        [StringLength(500)]
        public string? AlinacakAksiyon { get; set; }

        [StringLength(200)]
        public string? Sorumlu { get; set; }

        [StringLength(200)]
        public string? IlgiliStandart { get; set; }

        public int SiraNo { get; set; } = 1;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulIcDisHususDegerlendirmeId")]
        public virtual OkulIcDisHususDegerlendirme? OkulIcDisHususDegerlendirme { get; set; }
    }
}

