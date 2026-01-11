using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulIlgiliTarafAnaliziDetaylari")]
    public class OkulIlgiliTarafAnaliziDetay
    {
        [Key]
        public int OkulIlgiliTarafAnaliziDetayId { get; set; }

        [Required]
        public int OkulIlgiliTarafAnaliziId { get; set; }

        [Required]
        [StringLength(200)]
        public string IlgiliTaraf { get; set; }

        [StringLength(500)]
        public string? Beklentiler { get; set; }

        [StringLength(200)]
        public string? Etkisi { get; set; }

        [StringLength(200)]
        public string? IzlemeYontemi { get; set; }

        [StringLength(100)]
        public string? Siklik { get; set; }

        [StringLength(200)]
        public string? Sorumlu { get; set; }

        [StringLength(500)]
        public string? IlgiliStandartlar { get; set; }

        public int SiraNo { get; set; } = 1;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulIlgiliTarafAnaliziId")]
        public virtual OkulIlgiliTarafAnalizi? OkulIlgiliTarafAnalizi { get; set; }
    }
}

