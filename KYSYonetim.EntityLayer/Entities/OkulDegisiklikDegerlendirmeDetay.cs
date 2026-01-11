using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulDegisiklikDegerlendirmeDetaylari")]
    public class OkulDegisiklikDegerlendirmeDetay
    {
        [Key]
        public int OkulDegisiklikDegerlendirmeDetayId { get; set; }

        [Required]
        public int OkulDegisiklikDegerlendirmeId { get; set; }

        [Required]
        public DateTime TalepTarihi { get; set; } = DateTime.Now;

        [StringLength(1000)]
        public string? DegerlendirmeKriterleri { get; set; }

        [Required]
        [StringLength(50)]
        public string RiskFirsatAnalizi { get; set; } = "Risk"; // Risk veya Fırsat

        [Required]
        [StringLength(50)]
        public string OnayDurumu { get; set; } = "Onaylandı"; // Onaylandı veya Reddedildi

        [StringLength(200)]
        public string? SorumluKisi { get; set; }

        public DateTime? UygulamaTarihi { get; set; }

        [StringLength(1000)]
        public string? IzlemeSonucu { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulDegisiklikDegerlendirmeId")]
        public virtual OkulDegisiklikDegerlendirme? OkulDegisiklikDegerlendirme { get; set; }
    }
}

