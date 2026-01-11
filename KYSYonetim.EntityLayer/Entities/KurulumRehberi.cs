using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("KurulumRehberi")]
    public class KurulumRehberi
    {
        [Key]
        public int KurulumRehberiId { get; set; }

        [Required]
        [StringLength(200)]
        public string Baslik { get; set; } = "Entegre Yönetim Sistemi Kurulum Yolculuğu";

        [StringLength(500)]
        public string? AltAciklama { get; set; }

        [Column(TypeName = "ntext")]
        public string? HeroIcerik { get; set; }

        public bool Aktif { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        public int OlusturanKullaniciId { get; set; }

        // Navigation Properties
        public virtual ICollection<KurulumRehberiAdim> Adimlar { get; set; } = new List<KurulumRehberiAdim>();
    }
}

