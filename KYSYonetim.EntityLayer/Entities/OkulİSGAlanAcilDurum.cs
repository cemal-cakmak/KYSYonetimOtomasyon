using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulİSGAlanAcilDurumlar")]
    public class OkulİSGAlanAcilDurum
    {
        [Key]
        public int OkulİSGAlanAcilDurumId { get; set; }

        [Required]
        public int OkulİSGAlanId { get; set; }

        [Required]
        [StringLength(200)]
        public string AcilDurumAdi { get; set; }

        [StringLength(500)]
        public string? Aciklama { get; set; }

        [StringLength(500)]
        public string? YapilacakIslemler { get; set; }

        [StringLength(100)]
        public string? IletisimBilgisi { get; set; }

        public int SiraNo { get; set; } = 1;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulİSGAlanId")]
        public virtual OkulİSGAlan? OkulİSGAlan { get; set; }
    }
}

