using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulTatbikatDetaylari")]
    public class OkulTatbikatDetay
    {
        [Key]
        public int OkulTatbikatDetayId { get; set; }

        [Required]
        public int OkulTatbikatId { get; set; }

        [StringLength(100)]
        public string? TatbikatNo { get; set; }

        [StringLength(50)]
        public string? TatbikatTuru { get; set; } // Yangın, Deprem, Tahliye

        public DateTime? Tarih { get; set; }

        public int? KatilanOgretmenSayisi { get; set; }

        public int? KatilanOgrenciSayisi { get; set; }

        [StringLength(200)]
        public string? BirimGorev { get; set; }

        [StringLength(100)]
        public string? KatilimDurumu { get; set; }

        [StringLength(500)]
        public string? TatbikatSonucu { get; set; }

        [StringLength(200)]
        public string? SorumluBirimKisi { get; set; }

        [StringLength(1000)]
        public string? TatbikatNotlari { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulTatbikatId")]
        public virtual OkulTatbikat? OkulTatbikat { get; set; }
    }
}

