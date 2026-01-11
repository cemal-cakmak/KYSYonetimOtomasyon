using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OlusturulanDokumanlar")]
    public class OlusturulanDokuman
    {
        [Key]
        public int DokumanId { get; set; }

        [Required]
        public int BasvuruId { get; set; }

        [Required]
        public int SablonId { get; set; }

        [Required]
        [StringLength(200)]
        public string DosyaAdi { get; set; }

        [StringLength(500)]
        public string? DosyaYolu { get; set; }

        [StringLength(500)]
        public string? KlasorYolu { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("BasvuruId")]
        public virtual Basvuru Basvuru { get; set; }

        [ForeignKey("SablonId")]
        public virtual Sablon Sablon { get; set; }
    }
}

