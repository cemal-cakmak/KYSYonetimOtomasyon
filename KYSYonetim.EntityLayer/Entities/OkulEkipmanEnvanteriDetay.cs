using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulEkipmanEnvanteriDetaylari")]
    public class OkulEkipmanEnvanteriDetay
    {
        [Key]
        public int OkulEkipmanEnvanteriDetayId { get; set; }

        [Required]
        public int OkulEkipmanEnvanteriId { get; set; }

        [StringLength(100)]
        public string? EnvanterNo { get; set; }

        [StringLength(200)]
        public string? EkipmanDonanimAdi { get; set; }

        [StringLength(200)]
        public string? MarkaModel { get; set; }

        public int? Adet { get; set; }

        [StringLength(200)]
        public string? KullanimYeri { get; set; }

        [StringLength(200)]
        public string? SorumluBirimKisi { get; set; }

        [StringLength(100)]
        public string? BakimPeriyodu { get; set; }

        public DateTime? SonBakimTarihi { get; set; }

        [StringLength(50)]
        public string? Durum { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulEkipmanEnvanteriId")]
        public virtual OkulEkipmanEnvanteri? OkulEkipmanEnvanteri { get; set; }
    }
}

