using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulUygunsuzlukDetaylari")]
    public class OkulUygunsuzlukDetay
    {
        [Key]
        public int OkulUygunsuzlukDetayId { get; set; }

        [Required]
        public int OkulUygunsuzlukId { get; set; }

        [StringLength(100)]
        public string? FormNo { get; set; }

        [StringLength(500)]
        public string? UygunsuzlukTanimi { get; set; }

        public DateTime? TespitTarihi { get; set; }

        [StringLength(200)]
        public string? TespitEden { get; set; }

        [StringLength(1000)]
        public string? KokNedenAnalizi { get; set; }

        [StringLength(1000)]
        public string? DuzelticiFaaliyetler { get; set; }

        [StringLength(200)]
        public string? SorumluBirimKisi { get; set; }

        public DateTime? TamamlanmaTarihi { get; set; }

        [StringLength(500)]
        public string? EtkinlikKontrolu { get; set; }

        [StringLength(50)]
        public string? Durum { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulUygunsuzlukId")]
        public virtual OkulUygunsuzluk? OkulUygunsuzluk { get; set; }
    }
}

