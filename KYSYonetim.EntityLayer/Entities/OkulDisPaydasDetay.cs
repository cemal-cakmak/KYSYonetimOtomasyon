using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulDisPaydasDetaylari")]
    public class OkulDisPaydasDetay
    {
        [Key]
        public int OkulDisPaydasDetayId { get; set; }

        [Required]
        public int OkulDisPaydasId { get; set; }

        [Required]
        [StringLength(200)]
        public string PaydasAdi { get; set; }

        [StringLength(100)]
        public string? PaydasTipi { get; set; } // Belediye, İlçe Milli Eğitim, STK, vb.

        [StringLength(500)]
        public string? Aciklama { get; set; }

        [StringLength(100)]
        public string? IletisimBilgisi { get; set; }

        [StringLength(200)]
        public string? Etkisi { get; set; } // Etkisi bilgisi

        [StringLength(200)]
        public string? IlgiliStandart { get; set; } // İlgili standart bilgisi

        public int SiraNo { get; set; } = 1;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulDisPaydasId")]
        public virtual OkulDisPaydas? OkulDisPaydas { get; set; }
    }
}

