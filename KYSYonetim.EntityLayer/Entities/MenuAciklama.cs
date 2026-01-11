using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("MenuAciklamalar")]
    public class MenuAciklama
    {
        [Key]
        public int MenuAciklamaId { get; set; }

        [Required]
        [StringLength(100)]
        public string MenuKey { get; set; }

        [Required]
        [StringLength(200)]
        public string MenuAdi { get; set; }

        [Required]
        [StringLength(200)]
        public string AnaMenuAdi { get; set; }

        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime GuncellemeTarihi { get; set; } = DateTime.Now;

        public int? GuncelleyenKullaniciId { get; set; }

        // Navigation Properties
        [ForeignKey("GuncelleyenKullaniciId")]
        public virtual Kullanici? GuncelleyenKullanici { get; set; }
    }
}

