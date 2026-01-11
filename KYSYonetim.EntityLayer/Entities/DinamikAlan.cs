using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("DinamikAlanlar")]
    public class DinamikAlan
    {
        [Key]
        public int DinamikAlanId { get; set; }

        [Required]
        public int SablonId { get; set; }

        [Required]
        [StringLength(100)]
        public string AlanAdi { get; set; } // {okul_adi}, {okul_adresi}, vb.

        [StringLength(50)]
        public string? AlanTipi { get; set; } // Text, Number, Date, vb.

        [StringLength(500)]
        public string? Aciklama { get; set; }

        // Navigation Properties
        [ForeignKey("SablonId")]
        public virtual Sablon Sablon { get; set; }
    }
}

