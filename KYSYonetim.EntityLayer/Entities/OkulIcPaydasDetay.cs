using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulIcPaydasDetaylari")]
    public class OkulIcPaydasDetay
    {
        [Key]
        public int OkulIcPaydasDetayId { get; set; }

        [Required]
        public int OkulIcPaydasId { get; set; }

        [Required]
        [StringLength(200)]
        public string PaydasAdi { get; set; }

        [StringLength(100)]
        public string? PaydasTipi { get; set; } // Öğrenci, Öğretmen, Veli, İdareci, vb.

        [StringLength(500)]
        public string? Aciklama { get; set; }

        [StringLength(200)]
        public string? Etkisi { get; set; } // Etkisi bilgisi

        [StringLength(200)]
        public string? IlgiliStandart { get; set; } // İlgili standart bilgisi

        public int SiraNo { get; set; } = 1;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulIcPaydasId")]
        public virtual OkulIcPaydas? OkulIcPaydas { get; set; }
    }
}

