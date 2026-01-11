using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulİSGAlanIlkyardimcilar")]
    public class OkulİSGAlanIlkyardimci
    {
        [Key]
        public int OkulİSGAlanIlkyardimciId { get; set; }

        [Required]
        public int OkulİSGAlanId { get; set; }

        [Required]
        [StringLength(100)]
        public string Adi { get; set; }

        [Required]
        [StringLength(100)]
        public string Soyadi { get; set; }

        [StringLength(100)]
        public string? Unvani { get; set; } // Öğretmen, İdareci, vb.

        [StringLength(20)]
        public string? Telefon { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(50)]
        public string? SertifikaNo { get; set; }

        public DateTime? SertifikaGecerlilikTarihi { get; set; }

        public int SiraNo { get; set; } = 1;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulİSGAlanId")]
        public virtual OkulİSGAlan? OkulİSGAlan { get; set; }
    }
}

