using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulIcDisHususIzlemeDetaylari")]
    public class OkulIcDisHususIzlemeDetay
    {
        [Key]
        public int OkulIcDisHususIzlemeDetayId { get; set; }

        [Required]
        public int OkulIcDisHususIzlemeId { get; set; }

        [Required]
        [StringLength(200)]
        public string PaydasAdi { get; set; }

        [StringLength(100)]
        public string? PaydasTipi { get; set; }

        [StringLength(200)]
        public string? IzlemeYontemi { get; set; }

        [StringLength(100)]
        public string? GozdenGecirmeSikligi { get; set; }

        [StringLength(200)]
        public string? Sorumlu { get; set; }

        [StringLength(500)]
        public string? IlgiliStandartlar { get; set; }

        public int SiraNo { get; set; } = 1;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulIcDisHususIzlemeId")]
        public virtual OkulIcDisHususIzleme? OkulIcDisHususIzleme { get; set; }
    }
}

