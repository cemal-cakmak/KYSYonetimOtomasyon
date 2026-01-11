using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulRiskDegerlendirmeDetaylari")]
    public class OkulRiskDegerlendirmeDetay
    {
        [Key]
        public int OkulRiskDegerlendirmeDetayId { get; set; }

        [Required]
        public int OkulRiskDegerlendirmeId { get; set; }

        [Required]
        public int RiskNo { get; set; } = 1;

        [StringLength(200)]
        public string? BolumBirim { get; set; }

        [StringLength(200)]
        public string? TehlikeKaynagi { get; set; }

        [StringLength(500)]
        public string? Tehlike { get; set; }

        [StringLength(1000)]
        public string? TespitEdilenRisk { get; set; }

        [Required]
        [Range(1, 5)]
        public int Olasilik { get; set; } = 1;

        [Required]
        [Range(1, 5)]
        public int Siddet { get; set; } = 1;

        [Required]
        public int RiskPuani { get; set; } = 1;

        [StringLength(1000)]
        public string? AlinacakOnlemler { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulRiskDegerlendirmeId")]
        public virtual OkulRiskDegerlendirme? OkulRiskDegerlendirme { get; set; }
    }
}

