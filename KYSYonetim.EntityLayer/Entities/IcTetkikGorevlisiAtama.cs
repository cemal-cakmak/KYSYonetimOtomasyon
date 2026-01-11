using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("IcTetkikGorevlisiAtamalari")]
    public class IcTetkikGorevlisiAtama
    {
        [Key]
        public int AtamaId { get; set; }

        [Required]
        public int OkulId { get; set; }

        [Required]
        public int IcTetkikGorevlisiId { get; set; }

        public DateTime AtamaTarihi { get; set; } = DateTime.Now;

        public DateTime? BitisTarihi { get; set; } // Atama bitiş tarihi (opsiyonel)

        [StringLength(50)]
        public string Durum { get; set; } = "Aktif"; // Aktif, Tamamlandi, Iptal

        [StringLength(500)]
        public string? Aciklama { get; set; }

        public int? AtayanKullaniciId { get; set; } // Atamayı yapan admin

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }

        [ForeignKey("IcTetkikGorevlisiId")]
        public virtual IcTetkikGorevlisi? IcTetkikGorevlisi { get; set; }

        [ForeignKey("AtayanKullaniciId")]
        public virtual Kullanici? AtayanKullanici { get; set; }
    }
}

