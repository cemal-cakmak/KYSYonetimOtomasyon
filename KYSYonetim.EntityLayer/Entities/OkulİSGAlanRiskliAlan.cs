using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulİSGAlanRiskliAlanlar")]
    public class OkulİSGAlanRiskliAlan
    {
        [Key]
        public int OkulİSGAlanRiskliAlanId { get; set; }

        [Required]
        public int OkulİSGAlanId { get; set; }

        [Required]
        [StringLength(200)]
        public string AlanAdi { get; set; }

        [StringLength(500)]
        public string? Aciklama { get; set; }

        [StringLength(100)]
        public string? RiskSeviyesi { get; set; } // Düşük, Orta, Yüksek, Çok Yüksek

        [StringLength(500)]
        public string? AlinacakOnlemler { get; set; }

        public int SiraNo { get; set; } = 1;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulİSGAlanId")]
        public virtual OkulİSGAlan? OkulİSGAlan { get; set; }
    }
}

