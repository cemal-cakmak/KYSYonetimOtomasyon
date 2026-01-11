using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulDokumanKayitListesiDetaylari")]
    public class OkulDokumanKayitListesiDetay
    {
        [Key]
        public int OkulDokumanKayitListesiDetayId { get; set; }

        [Required]
        public int OkulDokumanKayitListesiId { get; set; }

        [StringLength(50)]
        public string? No { get; set; }

        [StringLength(500)]
        public string? DokumanKayitAdi { get; set; }

        [StringLength(100)]
        public string? DokumanKodu { get; set; }

        [StringLength(50)]
        public string? RevizyonNo { get; set; }

        public DateTime? YayinTarihi { get; set; }

        [StringLength(200)]
        public string? SorumluBirimKisi { get; set; }

        [StringLength(100)]
        public string? SaklamaSuresi { get; set; }

        [StringLength(200)]
        public string? SaklamaYeri { get; set; }

        [StringLength(50)]
        public string? Durum { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulDokumanKayitListesiId")]
        public virtual OkulDokumanKayitListesi? OkulDokumanKayitListesi { get; set; }
    }
}

