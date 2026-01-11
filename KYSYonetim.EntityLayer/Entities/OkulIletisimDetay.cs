using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulIletisimDetaylari")]
    public class OkulIletisimDetay
    {
        [Key]
        public int OkulIletisimDetayId { get; set; }

        [Required]
        public int OkulIletisimId { get; set; }

        [StringLength(100)]
        public string? KayitNo { get; set; }

        [StringLength(50)]
        public string? IletisimTuru { get; set; } // İç İletişim / Dış İletişim

        [StringLength(500)]
        public string? KonuIcerik { get; set; }

        public DateTime? Tarih { get; set; }

        [StringLength(200)]
        public string? GondericiAlici { get; set; }

        [StringLength(200)]
        public string? IletisimKanali { get; set; } // E-posta, Toplantı, Duyuru vb.

        [StringLength(200)]
        public string? SorumluBirimKisi { get; set; }

        [StringLength(500)]
        public string? IzlemeYontemi { get; set; }

        [StringLength(50)]
        public string? Durum { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulIletisimId")]
        public virtual OkulIletisim? OkulIletisim { get; set; }
    }
}

