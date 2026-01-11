using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("IcTetkikGorevlileri")]
    public class IcTetkikGorevlisi
    {
        [Key]
        public int IcTetkikGorevlisiId { get; set; }

        [Required]
        [StringLength(100)]
        public string Ad { get; set; }

        [Required]
        [StringLength(100)]
        public string Soyad { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(255)]
        public string? Sifre { get; set; } // Login için şifre (hashleme yok - direkt kaydediliyor)

        [StringLength(20)]
        public string? Telefon { get; set; }

        [StringLength(500)]
        public string? Adres { get; set; }

        [StringLength(200)]
        public string? Unvan { get; set; }

        [StringLength(500)]
        public string? Notlar { get; set; }

        public bool AktifMi { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        // Navigation Properties
        public virtual ICollection<IcTetkikGorevlisiBelge> IcTetkikGorevlisiBelgeler { get; set; } = new List<IcTetkikGorevlisiBelge>();
        public virtual ICollection<IcTetkikGorevlisiAtama> Atamalar { get; set; } = new List<IcTetkikGorevlisiAtama>();
    }
}

