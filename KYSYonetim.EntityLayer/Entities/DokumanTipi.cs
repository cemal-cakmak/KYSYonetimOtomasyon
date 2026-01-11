using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("DokumanTipleri")]
    public class DokumanTipi
    {
        [Key]
        public int DokumanTipiId { get; set; }

        [Required]
        [StringLength(200)]
        public string TipAdi { get; set; } // Entegre Politika, Resmi Yazı, Rapor, Talimat

        [StringLength(500)]
        public string? Aciklama { get; set; }

        public int SiraNo { get; set; }

        public bool AktifMi { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<Dokuman> Dokumanlar { get; set; } = new List<Dokuman>();
    }
}

