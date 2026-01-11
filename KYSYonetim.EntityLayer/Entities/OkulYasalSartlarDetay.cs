using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulYasalSartlarDetaylari")]
    public class OkulYasalSartlarDetay
    {
        [Key]
        public int OkulYasalSartlarDetayId { get; set; }

        [Required]
        public int OkulYasalSartlarId { get; set; }

        [Required]
        [StringLength(200)]
        public string MevzuatAdi { get; set; }

        [StringLength(100)]
        public string? MevzuatNo { get; set; }

        [StringLength(500)]
        public string? Aciklama { get; set; }

        public DateTime? GecerlilikTarihi { get; set; }

        [StringLength(100)]
        public string? MevzuatTipi { get; set; } // Yasa, Yönetmelik, Genelge, vb.

        public int SiraNo { get; set; } = 1;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulYasalSartlarId")]
        public virtual OkulYasalSartlar? OkulYasalSartlar { get; set; }
    }
}

